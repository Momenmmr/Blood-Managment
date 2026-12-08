using System.Net;
using System.Net.Sockets;

namespace Blood_Managment;

public sealed class NetworkServerForm : Form
{
    private readonly BloodBankTcpServer server = new();
    private readonly TextBox txtPort = new() { Text = "5050", Width = 90 };
    private readonly Button btnStart = new() { Text = "Start Server", Width = 120 };
    private readonly Button btnStop = new() { Text = "Stop Server", Width = 120, Enabled = false };
    private readonly Label lblStatus = new() { Text = "Stopped", AutoSize = true };
    private readonly ListBox lstClients = new() { Dock = DockStyle.Fill };
    private readonly ListBox lstLog = new() { Dock = DockStyle.Fill };
    private bool closingAfterStop;

    public NetworkServerForm()
    {
        Text = "Blood Bank Network Server";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(800, 500);
        BackColor = Color.FromArgb(244, 243, 244);
        Font = new Font("Segoe UI", 9F);

        Label lblPort = new() { Text = "Port:", AutoSize = true, Anchor = AnchorStyles.Left };
        Label lblStatusTitle = new() { Text = "Status:", AutoSize = true, Anchor = AnchorStyles.Left };
        TableLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 3
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 60));

        FlowLayoutPanel toolbar = new() { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        toolbar.Controls.AddRange(new Control[] { lblPort, txtPort, btnStart, btnStop, lblStatusTitle, lblStatus });

        GroupBox clientsGroup = new() { Text = "Connected clients", Dock = DockStyle.Fill };
        clientsGroup.Controls.Add(lstClients);
        GroupBox logGroup = new() { Text = "Server activity", Dock = DockStyle.Fill };
        logGroup.Controls.Add(lstLog);

        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(clientsGroup, 0, 1);
        root.Controls.Add(logGroup, 0, 2);
        Controls.Add(root);

        StyleButton(btnStart);
        StyleButton(btnStop);
        server.Log += Server_Log;
        server.ClientsChanged += Server_ClientsChanged;
        btnStart.Click += StartServer_Click;
        btnStop.Click += StopServer_Click;
        FormClosing += NetworkServerForm_FormClosing;
    }

    private async void StartServer_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out int port) || port is < 1 or > 65535)
        {
            MessageBox.Show(this, "Enter a valid port from 1 to 65535.", "Invalid Port",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        catch (Exception ex) when (ex is SocketException or InvalidOperationException or ArgumentOutOfRangeException)
        {
            lblStatus.Text = "Network Error";
            btnStart.Enabled = true;
            MessageBox.Show(this, "Could not start the server: " + ex.Message, "Server Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            MessageBox.Show(this, "Could not stop the server cleanly: " + ex.Message,
                "Server Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        bool stopped = !server.IsRunning;
        if (!IsDisposed)
        {
            txtPort.Enabled = stopped;
            btnStart.Enabled = stopped;
            btnStop.Enabled = !stopped;
            lblStatus.Text = stopped ? "Stopped" : "Network Error — server may still be running";
        }

        return stopped;
    }

    private async void NetworkServerForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (closingAfterStop || !server.IsRunning)
        {
            return;
        }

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
        {
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(new Action(() => AddLog(e.Message)));
            }
            catch (InvalidOperationException ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not post server log update: " + ex.Message);
            }
            return;
        }

        AddLog(e.Message);
    }

    private void AddLog(string message)
    {
        if (IsDisposed)
        {
            return;
        }

        lstLog.Items.Add($"{DateTime.Now:HH:mm:ss}  {message}");
        if (lstLog.Items.Count > 500)
        {
            lstLog.Items.RemoveAt(0);
        }
        lstLog.TopIndex = lstLog.Items.Count - 1;
    }

    private void Server_ClientsChanged(object? sender, EventArgs e)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(new Action(UpdateClients));
            }
            catch (InvalidOperationException ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not post client list update: " + ex.Message);
            }
            return;
        }

        UpdateClients();
    }

    private void UpdateClients()
    {
        if (IsDisposed)
        {
            return;
        }

        lstClients.BeginUpdate();
        lstClients.Items.Clear();
        foreach (string client in server.ConnectedClients)
        {
            lstClients.Items.Add(client);
        }
        lstClients.EndUpdate();
    }

    private static void StyleButton(Button button)
    {
        button.BackColor = Color.FromArgb(165, 42, 50);
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Padding = new Padding(8, 4, 8, 4);
        button.Cursor = Cursors.Hand;
    }
}
