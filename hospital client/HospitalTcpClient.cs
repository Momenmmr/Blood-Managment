using System.Collections.Concurrent;
using System.Net.Sockets;
using BloodBank.Networking;

namespace hospital_client;

internal sealed class HospitalTcpClient : IDisposable
{
    private readonly SemaphoreSlim connectionSemaphore = new(1, 1);
    private readonly ConcurrentDictionary<string, TaskCompletionSource<NetworkMessage>> pendingRequests = new();
    private TcpClient? tcpClient;
    private FramedJsonConnection? connection;
    private CancellationTokenSource? receiveCancellation;
    private Task? receiveTask;
    private int disposed;

    public event EventHandler<ConnectionStateChangedEventArgs>? ConnectionStateChanged;
    public event EventHandler? NotificationReceived;

    public bool IsConnected => tcpClient?.Connected == true && connection != null;

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref disposed) != 0, this);
        await connectionSemaphore.WaitAsync(cancellationToken);
        try
        {
            if (IsConnected)
            {
                return;
            }

            CloseConnection();
            ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs("Connecting..."));

            using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(5));
            TcpClient client = new();
            try
            {
                await client.ConnectAsync("127.0.0.1", 5050, timeout.Token);
            }
            catch
            {
                client.Dispose();
                throw;
            }

            client.NoDelay = true;
            tcpClient = client;
            connection = new FramedJsonConnection(client.GetStream());
            receiveCancellation = new CancellationTokenSource();
            ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs("Connected"));
            receiveTask = ReceiveMessagesAsync(connection, receiveCancellation.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs("Connection failed"));
            throw new TimeoutException("The server did not respond within 5 seconds.");
        }
        catch (Exception ex) when (ex is SocketException or IOException or ObjectDisposedException)
        {
            ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs("Connection failed"));
            throw;
        }
        finally
        {
            connectionSemaphore.Release();
        }
    }

    public async Task DisconnectAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref disposed) != 0, this);
        await connectionSemaphore.WaitAsync(cancellationToken);
        try
        {
            ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs("Disconnecting..."));
            Task? activeReceiveTask = receiveTask;
            receiveTask = null;
            CloseConnection();
            FailPendingRequests(new IOException("The Hospital Client disconnected from the server."));

            if (activeReceiveTask != null)
            {
                await activeReceiveTask.ConfigureAwait(false);
            }

            ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs("Disconnected"));
        }
        finally
        {
            connectionSemaphore.Release();
        }
    }

    public Task<NetworkMessage> GetDashboardDataAsync(CancellationToken cancellationToken)
    {
        return SendCorrelatedRequestAsync(new NetworkMessage
        {
            Type = "DashboardQuery",
            RequestId = Guid.NewGuid().ToString("N")
        }, cancellationToken);
    }

    public Task<NetworkMessage> SubmitBloodRequestAsync(
        NetworkMessage request, CancellationToken cancellationToken)
    {
        return SendCorrelatedRequestAsync(request, cancellationToken);
    }

    private async Task<NetworkMessage> SendCorrelatedRequestAsync(
        NetworkMessage request, CancellationToken cancellationToken)
    {
        if (!IsConnected || connection == null)
        {
            throw new InvalidOperationException("Connect to the server before sending a request.");
        }

        string requestId = request.RequestId ?? throw new ArgumentException(
            "A unique request ID is required.", nameof(request));
        TaskCompletionSource<NetworkMessage> completion = new(
            TaskCreationOptions.RunContinuationsAsynchronously);
        if (!pendingRequests.TryAdd(requestId, completion))
        {
            throw new InvalidOperationException("This request is already being submitted.");
        }

        try
        {
            await connection.WriteMessageAsync(request, cancellationToken);
            return await completion.Task.WaitAsync(cancellationToken);
        }
        finally
        {
            pendingRequests.TryRemove(requestId, out _);
        }
    }

    private async Task ReceiveMessagesAsync(
        FramedJsonConnection activeConnection, CancellationToken cancellationToken)
    {
        Exception? disconnectError = null;
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                NetworkMessage? message = await activeConnection.ReadMessageAsync(cancellationToken);
                if (message == null)
                {
                    break;
                }

                if (message.Type == "Notification")
                {
                    NotificationReceived?.Invoke(this, EventArgs.Empty);
                    continue;
                }

                if (message.RequestId != null && pendingRequests.TryGetValue(message.RequestId, out var completion))
                {
                    completion.TrySetResult(message);
                }
            }

            if (!cancellationToken.IsCancellationRequested)
            {
                disconnectError = new IOException("The server closed the connection.");
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException or InvalidDataException or System.Text.Json.JsonException)
        {
            disconnectError = ex;
        }
        finally
        {
            if (ReferenceEquals(connection, activeConnection))
            {
                CloseConnection();
                ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs("Disconnected"));
            }

            if (disconnectError != null)
            {
                FailPendingRequests(disconnectError);
            }
        }
    }

    private void FailPendingRequests(Exception exception)
    {
        foreach (var request in pendingRequests.Values)
        {
            request.TrySetException(exception);
        }
    }

    private void CloseConnection()
    {
        CancellationTokenSource? cancellation = receiveCancellation;
        receiveCancellation = null;
        FramedJsonConnection? activeConnection = connection;
        connection = null;
        TcpClient? client = tcpClient;
        tcpClient = null;
        cancellation?.Cancel();
        activeConnection?.Dispose();
        client?.Dispose();
        cancellation?.Dispose();
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) != 0)
        {
            return;
        }

        CloseConnection();
        foreach (var request in pendingRequests.Values)
        {
            request.TrySetCanceled();
        }

        connectionSemaphore.Dispose();
    }
}

internal sealed class ConnectionStateChangedEventArgs(string state) : EventArgs
{
    public string State { get; } = state;
}
