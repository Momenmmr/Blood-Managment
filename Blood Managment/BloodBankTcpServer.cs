using System.Data;
using System.Net;
using System.Net.Sockets;
using BloodBank.Networking;
using Microsoft.Data.SqlClient;

namespace Blood_Managment;

public sealed class BloodBankTcpServer
{
    private static readonly HashSet<string> BloodTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"
    };
    private static readonly HashSet<string> Priorities = new(StringComparer.OrdinalIgnoreCase)
    {
        "Normal", "Urgent"
    };

    private readonly object clientsSync = new();
    private readonly List<ClientSession> clients = new();
    private readonly object requestSync = new();
    private readonly Dictionary<string, RequestProcessingEntry> processedRequests = new(StringComparer.Ordinal);
    private readonly SemaphoreSlim stopSemaphore = new(1, 1);
    private TcpListener? listener;
    private CancellationTokenSource? serverCancellation;
    private Task? acceptLoopTask;
    private bool stopping;

    public event EventHandler<ServerLogEventArgs>? Log;
    public event EventHandler? ClientsChanged;
    public event EventHandler? BloodRequestProcessed;

    public bool IsRunning
    {
        get
        {
            lock (clientsSync)
            {
                return listener != null && !stopping;
            }
        }
    }

    public IReadOnlyList<string> ConnectedClients
    {
        get
        {
            lock (clientsSync)
            {
                return clients.Select(client => client.RemoteEndpoint).ToArray();
            }
        }
    }

    public Task StartAsync(int port)
    {
        if (port is < 1 or > IPEndPoint.MaxPort)
        {
            throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");
        }

        lock (clientsSync)
        {
            if (listener != null)
            {
                throw new InvalidOperationException("The server is already running or stopping.");
            }

            TcpListener newListener = new(IPAddress.Any, port);
            newListener.Start();
            listener = newListener;
            serverCancellation = new CancellationTokenSource();
            stopping = false;
            acceptLoopTask = AcceptClientsAsync(newListener, serverCancellation.Token);
        }

        WriteLog($"Server listening on {IPAddress.Any}:{port}.");
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        await stopSemaphore.WaitAsync().ConfigureAwait(false);
        try
        {
            await StopCoreAsync().ConfigureAwait(false);
        }
        finally
        {
            stopSemaphore.Release();
        }
    }

    private async Task StopCoreAsync()
    {
        TcpListener? listenerToStop;
        CancellationTokenSource? cancellation;
        Task? acceptTask;
        ClientSession[] sessions;

        lock (clientsSync)
        {
            if (listener == null)
            {
                return;
            }

            stopping = true;
            listenerToStop = listener;
            cancellation = serverCancellation;
            acceptTask = acceptLoopTask;
            sessions = clients.ToArray();
        }

        WriteLog("Stopping server and active client connections.");
        cancellation!.Cancel();
        listenerToStop!.Stop();
        foreach (ClientSession session in sessions)
        {
            session.Close();
        }

        if (acceptTask != null)
        {
            try
            {
                await acceptTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                WriteLog("Server accept loop cancelled.");
            }
        }

        await Task.WhenAll(sessions.Select(session => session.Completion.Task)).ConfigureAwait(false);

        lock (clientsSync)
        {
            listener = null;
            serverCancellation = null;
            acceptLoopTask = null;
            stopping = false;
        }

        cancellation.Dispose();
        WriteLog("Server stopped.");
    }

    private async Task AcceptClientsAsync(TcpListener activeListener, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            TcpClient tcpClient;
            try
            {
                tcpClient = await activeListener.AcceptTcpClientAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (ObjectDisposedException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (SocketException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (SocketException ex)
            {
                WriteLog("Accept failed: " + ex.Message);
                continue;
            }

            tcpClient.NoDelay = true;
            ClientSession session = new(tcpClient);
            bool accepted;
            lock (clientsSync)
            {
                accepted = !stopping && ReferenceEquals(listener, activeListener);
                if (accepted)
                {
                    clients.Add(session);
                }
            }

            if (!accepted)
            {
                session.Close();
                session.Completion.TrySetResult();
                continue;
            }

            WriteLog($"Client connected: {session.RemoteEndpoint}.");
            OnClientsChanged();
            _ = HandleClientAsync(session, cancellationToken);
        }
    }

    private async Task HandleClientAsync(ClientSession session, CancellationToken cancellationToken)
    {
        string? currentRequestId = null;
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                currentRequestId = null;
                NetworkMessage? request = await session.Connection
                    .ReadMessageAsync(cancellationToken).ConfigureAwait(false);
                if (request == null)
                {
                    break;
                }

                currentRequestId = request.RequestId;
                WriteLog($"Received {request.Type} from {session.RemoteEndpoint}.");
                NetworkMessage response = request.Type switch
                {
                    "InventoryQuery" => await HandleInventoryQueryAsync(request, cancellationToken)
                        .ConfigureAwait(false),
                    "DashboardQuery" => await HandleDashboardQueryAsync(request, cancellationToken)
                        .ConfigureAwait(false),
                    "SubmitBloodRequest" => await HandleBloodRequestAsync(
                        request, session, cancellationToken).ConfigureAwait(false),
                    _ => Error(request.RequestId, "Unsupported message type.")
                };

                await session.Connection.WriteMessageAsync(response, cancellationToken)
                    .ConfigureAwait(false);
                WriteLog($"Sent {response.Type} to {session.RemoteEndpoint}.");
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            WriteLog($"Client handler cancelled for {session.RemoteEndpoint}.");
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            WriteLog($"Client connection ended ({session.RemoteEndpoint}): {ex.Message}");
        }
        catch (Exception ex)
        {
            WriteLog($"Client processing error ({session.RemoteEndpoint}): {ex}");
            try
            {
                await session.Connection.WriteMessageAsync(
                    Error(currentRequestId, "The server could not process the message."), CancellationToken.None)
                    .ConfigureAwait(false);
            }
            catch (Exception sendException) when (
                sendException is IOException or SocketException or ObjectDisposedException or OperationCanceledException)
            {
                WriteLog($"Could not send error response to {session.RemoteEndpoint}: {sendException.Message}");
            }
        }
        finally
        {
            session.Close();
            lock (clientsSync)
            {
                clients.Remove(session);
            }

            session.Completion.TrySetResult();
            WriteLog($"Client disconnected: {session.RemoteEndpoint}.");
            OnClientsChanged();
        }
    }

    private async Task<NetworkMessage> HandleInventoryQueryAsync(
        NetworkMessage request, CancellationToken cancellationToken)
    {
        string? bloodType = BloodTypes.FirstOrDefault(value =>
            string.Equals(value, request.BloodType?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (bloodType == null)
        {
            return Error(request.RequestId, "Select a valid blood type.");
        }

        using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        using SqlCommand command = new(
            "SELECT AvailableUnits FROM Inventory WHERE BloodType = @BloodType", connection);
        command.Parameters.Add("@BloodType", SqlDbType.NVarChar, 3).Value = bloodType;
        object? result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        if (result == null || result == DBNull.Value)
        {
            return Error(request.RequestId, "The requested blood type is not present in inventory.");
        }

        return new NetworkMessage
        {
            Type = "InventoryResponse",
            RequestId = request.RequestId,
            BloodType = bloodType,
            AvailableUnits = Convert.ToInt32(result),
            Success = true,
            Message = $"Blood type {bloodType}: {Convert.ToInt32(result)} units available."
        };
    }

    private static async Task<NetworkMessage> HandleDashboardQueryAsync(
        NetworkMessage request, CancellationToken cancellationToken)
    {
        using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        long totalRequests;
        long approvedRequests;
        using (SqlCommand statisticsCommand = new(
            "SELECT COUNT_BIG(*), COUNT_BIG(CASE WHEN Status = @Approved THEN 1 END) FROM BloodRequests",
            connection))
        {
            statisticsCommand.Parameters.Add("@Approved", SqlDbType.NVarChar, 20).Value = "Approved";
            using SqlDataReader reader = await statisticsCommand.ExecuteReaderAsync(cancellationToken)
                .ConfigureAwait(false);
            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                throw new InvalidOperationException("The dashboard statistics query returned no result.");
            }

            totalRequests = reader.GetInt64(0);
            approvedRequests = reader.GetInt64(1);
        }

        List<RecentBloodRequest> recentRequests = new();
        using (SqlCommand recentRequestsCommand = new(@"
            SELECT TOP (3) RequestID, PatientName, BloodType, UnitsRequired,
                           Priority, Status, RequestDate
            FROM BloodRequests
            ORDER BY RequestDate DESC, RequestID DESC", connection))
        using (SqlDataReader reader = await recentRequestsCommand.ExecuteReaderAsync(cancellationToken)
            .ConfigureAwait(false))
        {
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                recentRequests.Add(new RecentBloodRequest
                {
                    RequestId = reader.GetInt32(0),
                    PatientName = reader.GetString(1),
                    BloodType = reader.GetString(2),
                    UnitsRequired = reader.GetInt32(3),
                    Priority = reader.GetString(4),
                    Status = reader.GetString(5),
                    RequestDate = reader.GetDateTime(6)
                });
            }
        }

        return new NetworkMessage
        {
            Type = "DashboardResponse",
            RequestId = request.RequestId,
            Success = true,
            TotalRequests = totalRequests,
            ApprovedRequests = approvedRequests,
            RecentRequests = recentRequests
        };
    }

    private async Task<NetworkMessage> HandleBloodRequestAsync(
        NetworkMessage request, ClientSession requestingClient, CancellationToken cancellationToken)
    {
        string patientName = request.PatientName?.Trim() ?? string.Empty;
        string hospital = request.Hospital?.Trim() ?? string.Empty;
        string? bloodType = BloodTypes.FirstOrDefault(value =>
            string.Equals(value, request.BloodType?.Trim(), StringComparison.OrdinalIgnoreCase));
        string? priority = Priorities.FirstOrDefault(value =>
            string.Equals(value, request.Priority?.Trim(), StringComparison.OrdinalIgnoreCase));
        int? unitsRequired = request.UnitsRequired;

        if (patientName.Length is 0 or > 100)
        {
            return Error(request.RequestId, "Patient name is required and must be 100 characters or fewer.");
        }

        if (hospital.Length is 0 or > 150)
        {
            return Error(request.RequestId, "Hospital is required and must be 150 characters or fewer.");
        }

        if (bloodType == null || !BloodTypes.Contains(bloodType))
        {
            return Error(request.RequestId, "Select a valid blood type.");
        }

        if (unitsRequired is null or <= 0)
        {
            return Error(request.RequestId, "Units required must be greater than zero.");
        }

        if (priority == null || !Priorities.Contains(priority))
        {
            return Error(request.RequestId, "Priority must be Normal or Urgent.");
        }

        string? requestKey = request.RequestId?.Trim();
        if (string.IsNullOrEmpty(requestKey) || requestKey.Length > 64)
        {
            return Error(request.RequestId, "A unique request ID of 1 to 64 characters is required.");
        }

        BloodRequestDetails details = new(patientName, hospital, bloodType, unitsRequired.Value, priority);
        RequestProcessingEntry entry;
        bool isNewRequest;
        lock (requestSync)
        {
            if (processedRequests.TryGetValue(requestKey, out entry!))
            {
                if (entry.Details != details)
                {
                    return Error(requestKey, "This request ID has already been used for different request details.");
                }

                isNewRequest = false;
            }
            else
            {
                if (processedRequests.Count >= 1024)
                {
                    string? completedRequest = processedRequests
                        .FirstOrDefault(pair => pair.Value.Completion.Task.IsCompleted).Key;
                    if (completedRequest != null)
                    {
                        processedRequests.Remove(completedRequest);
                    }
                }

                if (processedRequests.Count >= 1024)
                {
                    return Error(requestKey, "The server is processing its maximum number of unique requests. Try again shortly.");
                }

                entry = new RequestProcessingEntry(details);
                processedRequests.Add(requestKey, entry);
                isNewRequest = true;
            }
        }

        if (isNewRequest)
        {
            NetworkMessage response;
            try
            {
                response = await SaveBloodRequestAsync(
                    requestKey, details, cancellationToken).ConfigureAwait(false);
                entry.Completion.TrySetResult(response);
            }
            catch (Exception ex)
            {
                lock (requestSync)
                {
                    if (processedRequests.TryGetValue(requestKey, out RequestProcessingEntry? current) &&
                        ReferenceEquals(current, entry))
                    {
                        processedRequests.Remove(requestKey);
                    }
                }

                entry.Completion.TrySetException(ex);
                _ = entry.Completion.Task.Exception;
                throw;
            }

            if (response.Success == true)
            {
                BloodRequestProcessed?.Invoke(this, EventArgs.Empty);
            }

            WriteLog($"Blood request {response.Status} for {hospital}: {bloodType}, {unitsRequired} unit(s), ID {response.GeneratedRequestId}.");
            await BroadcastNotificationAsync(
                requestingClient,
                new NetworkMessage
                {
                    Type = "Notification",
                    Success = true,
                    Message = $"New blood request received from {hospital}: {bloodType}, {unitsRequired} unit(s), {priority} priority."
                }, cancellationToken).ConfigureAwait(false);
        }

        return await entry.Completion.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<NetworkMessage> SaveBloodRequestAsync(
        string requestKey, BloodRequestDetails details, CancellationToken cancellationToken)
    {
        using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using SqlTransaction transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            int availableUnits;
            using (SqlCommand inventoryCommand = new(
                "SELECT AvailableUnits FROM Inventory WITH (UPDLOCK, HOLDLOCK) WHERE BloodType = @BloodType",
                connection, transaction))
            {
                inventoryCommand.Parameters.Add("@BloodType", SqlDbType.NVarChar, 3).Value = details.BloodType;
                object? inventoryResult = await inventoryCommand.ExecuteScalarAsync(cancellationToken)
                    .ConfigureAwait(false);
                if (inventoryResult == null || inventoryResult == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        $"Blood type {details.BloodType} is not present in inventory.");
                }

                availableUnits = Convert.ToInt32(inventoryResult);
            }

            bool approved = availableUnits >= details.UnitsRequired;
            string status = approved ? "Approved" : "Declined";
            if (approved)
            {
                using SqlCommand reserveCommand = new(@"
                    UPDATE Inventory
                    SET AvailableUnits = AvailableUnits - @Units,
                        ReservedUnits = ReservedUnits + @Units
                    WHERE BloodType = @BloodType AND AvailableUnits >= @Units", connection, transaction);
                reserveCommand.Parameters.Add("@Units", SqlDbType.Int).Value = details.UnitsRequired;
                reserveCommand.Parameters.Add("@BloodType", SqlDbType.NVarChar, 3).Value = details.BloodType;
                if (await reserveCommand.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false) != 1)
                {
                    throw new InvalidOperationException("Inventory changed before the reservation could be completed.");
                }

                availableUnits -= details.UnitsRequired;
            }

            int requestId;
            using (SqlCommand insertCommand = new(@"
                INSERT INTO BloodRequests
                    (PatientName, Hospital, BloodType, UnitsRequired, RequestDate, Priority, Status)
                OUTPUT INSERTED.RequestID
                VALUES
                    (@PatientName, @Hospital, @BloodType, @UnitsRequired, @RequestDate, @Priority, @Status)",
                connection, transaction))
            {
                insertCommand.Parameters.Add("@PatientName", SqlDbType.NVarChar, 100).Value = details.PatientName;
                insertCommand.Parameters.Add("@Hospital", SqlDbType.NVarChar, 150).Value = details.Hospital;
                insertCommand.Parameters.Add("@BloodType", SqlDbType.NVarChar, 3).Value = details.BloodType;
                insertCommand.Parameters.Add("@UnitsRequired", SqlDbType.Int).Value = details.UnitsRequired;
                insertCommand.Parameters.Add("@RequestDate", SqlDbType.Date).Value = DateTime.Today;
                insertCommand.Parameters.Add("@Priority", SqlDbType.NVarChar, 20).Value = details.Priority;
                insertCommand.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status;
                requestId = Convert.ToInt32(await insertCommand.ExecuteScalarAsync(cancellationToken)
                    .ConfigureAwait(false));
            }

            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            return new NetworkMessage
            {
                Type = "BloodRequestResponse",
                RequestId = requestKey,
                GeneratedRequestId = requestId,
                BloodType = details.BloodType,
                UnitsRequired = details.UnitsRequired,
                PatientName = details.PatientName,
                Hospital = details.Hospital,
                Priority = details.Priority,
                Status = status,
                AvailableUnits = availableUnits,
                Success = true,
                Message = approved
                    ? $"Your request has been approved. {details.UnitsRequired} {details.BloodType} units have been reserved."
                    : $"Only {availableUnits} {details.BloodType} units are currently available. You requested {details.UnitsRequired} units."
            };
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    private async Task BroadcastNotificationAsync(
        ClientSession requestingClient, NetworkMessage notification, CancellationToken cancellationToken)
    {
        ClientSession[] recipients;
        lock (clientsSync)
        {
            recipients = clients.Where(client => client != requestingClient).ToArray();
        }

        bool[] deliveryResults = await Task.WhenAll(recipients.Select(recipient =>
            SendNotificationAsync(recipient, notification, cancellationToken))).ConfigureAwait(false);
        int deliveredCount = deliveryResults.Count(delivered => delivered);
        if (recipients.Length > 0)
        {
            WriteLog($"Blood request notification delivered to {deliveredCount} of {recipients.Length} other client(s).");
        }
    }

    private async Task<bool> SendNotificationAsync(
        ClientSession recipient, NetworkMessage notification, CancellationToken cancellationToken)
    {
        try
        {
            await recipient.Connection.WriteMessageAsync(notification, cancellationToken)
                .ConfigureAwait(false);
            return true;
        }
        catch (Exception ex) when (
            ex is IOException or SocketException or ObjectDisposedException or OperationCanceledException)
        {
            WriteLog($"Notification delivery to {recipient.RemoteEndpoint} failed: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            WriteLog($"Unexpected notification delivery error for {recipient.RemoteEndpoint}: {ex}");
            return false;
        }
    }

    private static NetworkMessage Error(string? requestId, string message) => new()
    {
        Type = "ErrorResponse",
        RequestId = requestId,
        Success = false,
        Message = message
    };

    private void WriteLog(string message) => Log?.Invoke(this, new ServerLogEventArgs(message));
    private void OnClientsChanged() => ClientsChanged?.Invoke(this, EventArgs.Empty);

    private sealed record BloodRequestDetails(
        string PatientName, string Hospital, string BloodType, int UnitsRequired, string Priority);

    private sealed class RequestProcessingEntry
    {
        public RequestProcessingEntry(BloodRequestDetails details)
        {
            Details = details;
            Completion = new TaskCompletionSource<NetworkMessage>(
                TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public BloodRequestDetails Details { get; }
        public TaskCompletionSource<NetworkMessage> Completion { get; }
    }

    private sealed class ClientSession
    {
        private int closed;

        public ClientSession(TcpClient client)
        {
            Client = client;
            RemoteEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown client";
            Connection = new FramedJsonConnection(client.GetStream());
            Completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public TcpClient Client { get; }
        public string RemoteEndpoint { get; }
        public FramedJsonConnection Connection { get; }
        public TaskCompletionSource Completion { get; }

        public void Close()
        {
            if (Interlocked.Exchange(ref closed, 1) != 0)
            {
                return;
            }

            Connection.Dispose();
            Client.Dispose();
        }
    }
}

public sealed class ServerLogEventArgs : EventArgs
{
    public ServerLogEventArgs(string message) => Message = message;
    public string Message { get; }
}
