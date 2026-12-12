
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Blood_Managment;

public sealed partial class NetworkServerForm : Form
{
    private readonly BloodBankTcpServer server = new();
    private bool closingAfterStop;

    public NetworkServerForm()
    {
        InitializeComponent();

        server.Log += Server_Log;
        server.ClientsChanged += Server_ClientsChanged;
        server.BloodRequestProcessed += Server_BloodRequestProcessed;

        btnStart.Click += StartServer_Click;
        btnStop.Click += StopServer_Click;

        FormClosing += NetworkServerForm_FormClosing;
    }

    private async void StartServer_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out int port) ||
            port is < 1 or > 65535)
        {
            MessageBox.Show(
                this,
                "Enter a valid port from 1 to 65535.",
                "Invalid Port",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        btnStart.Enabled = false;
        lblStatus.Text = "Starting...";

        try
        {
            await server.StartAsync(port);

            lblStatus.Text = $"Listening on {IPAddress.Any}:{port}";
            txtPort.Enabled = false;
            btnStop.Enabled = true;

            AddLog($"Server started on port {port}.");
        }
        catch (Exception ex) when (
            ex is SocketException ||
            ex is InvalidOperationException ||
            ex is ArgumentOutOfRangeException)
        {
            lblStatus.Text = "Network Error";
            btnStart.Enabled = true;

            MessageBox.Show(
                this,
                "Could not start the server: " + ex.Message,
                "Server Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void StopServer_Click(object? sender, EventArgs e)
    {
        await ShutdownAsync();
    }

    public async Task<bool> ShutdownAsync()
    {
        btnStop.Enabled = false;
        lblStatus.Text = "Stopping...";

        try
        {
            await server.StopAsync();
        }
        catch (Exception ex)
        {
            AddLog("Error while stopping server: " + ex);

            MessageBox.Show(
                this,
                "Could not stop the server cleanly: " + ex.Message,
                "Server Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        bool stopped = !server.IsRunning;

        if (!IsDisposed)
        {
            txtPort.Enabled = stopped;
            btnStart.Enabled = stopped;
            btnStop.Enabled = !stopped;

            lblStatus.Text = stopped
                ? "Stopped"
                : "Network Error — server may still be running";
        }

        return stopped;
    }

    private async void NetworkServerForm_FormClosing(
        object? sender,
        FormClosingEventArgs e)
    {
        if (closingAfterStop || !server.IsRunning)
            return;

        e.Cancel = true;

        if (await ShutdownAsync())
        {
            closingAfterStop = true;
            Close();
        }
    }

    private void Server_Log(object? sender, ServerLogEventArgs e)
    {
        if (IsDisposed || !IsHandleCreated)
            return;

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(new Action(() => AddLog(e.Message)));
            }
            catch (InvalidOperationException ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Could not post server log update: " + ex.Message);
            }

            return;
        }

        AddLog(e.Message);
    }

    private void AddLog(string message)
    {
        if (IsDisposed)
            return;

        lstLog.Items.Add($"{DateTime.Now:HH:mm:ss}  {message}");

        if (lstLog.Items.Count > 500)
            lstLog.Items.RemoveAt(0);

        if (lstLog.Items.Count > 0)
            lstLog.TopIndex = lstLog.Items.Count - 1;
    }

    public event EventHandler? BloodRequestProcessed;

    private void Server_BloodRequestProcessed(object? sender, EventArgs e)
    {
        if (IsDisposed || !IsHandleCreated)
            return;

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(new Action(() => BloodRequestProcessed?.Invoke(this, EventArgs.Empty)));
            }
            catch (InvalidOperationException ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Could not post processed-request refresh: " + ex.Message);
            }

            return;
        }

        BloodRequestProcessed?.Invoke(this, EventArgs.Empty);
    }

    private void Server_ClientsChanged(object? sender, EventArgs e)
    {
        if (IsDisposed || !IsHandleCreated)
            return;

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(new Action(UpdateClients));
            }
            catch (InvalidOperationException ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Could not post client list update: " + ex.Message);
            }

            return;
        }

        UpdateClients();
    }

    private void UpdateClients()
    {
        if (IsDisposed)
            return;

        lstClients.BeginUpdate();

        try
        {
            lstClients.Items.Clear();

            foreach (string client in server.ConnectedClients)
            {
                lstClients.Items.Add(client);
            }
        }
        finally
        {
            lstClients.EndUpdate();
        }
    }

    private void root_Paint(object sender, PaintEventArgs e)
    {

    }

    private void NetworkServerForm_Load(object sender, EventArgs e)
    {

    }
}