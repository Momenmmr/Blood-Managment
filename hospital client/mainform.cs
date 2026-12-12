using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Net.Sockets;
using BloodBank.Networking;

namespace hospital_client
{
    public partial class mainform : UserControl
    {
        private readonly HospitalTcpClient tcpClient = new();
        private readonly SemaphoreSlim dashboardRefreshSemaphore = new(1, 1);
        private readonly CancellationTokenSource lifetimeCancellation = new();

        public mainform()
        {
            InitializeComponent();
            dashboardPage1.ConnectRequested += DashboardPage_ConnectRequested;
            dashboardPage1.SetConnectionState("Disconnected");
            tcpClient.ConnectionStateChanged += TcpClient_ConnectionStateChanged;
            tcpClient.NotificationReceived += TcpClient_NotificationReceived;
            requestBloodPage1.AttachTcpClient(tcpClient);
            requestBloodPage1.RequestSaved += RequestBloodPage_RequestSaved;
            Disposed += Mainform_Disposed;
            dashboardPage1.SetDashboardUnavailable("Connect to the server to load dashboard data.");
            ShowPage(dashboardPage1, button1);
        }

        private async void DashboardPage_ConnectRequested(object? sender, EventArgs e)
        {
            try
            {
                if (tcpClient.IsConnected)
                {
                    await tcpClient.DisconnectAsync(CancellationToken.None);
                }
                else
                {
                    await tcpClient.ConnectAsync(CancellationToken.None);
                }
            }
            catch (Exception ex) when (ex is SocketException or IOException or TimeoutException or ObjectDisposedException or InvalidOperationException)
            {
                dashboardPage1.SetConnectionState(tcpClient.IsConnected ? "Connected" : "Disconnected");
                if (!IsDisposed)
                {
                    MessageBox.Show(this, "The Blood Bank server connection could not be changed: " + ex.Message,
                        "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void TcpClient_ConnectionStateChanged(object? sender, ConnectionStateChangedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => ApplyConnectionState(e.State)));
                return;
            }

            ApplyConnectionState(e.State);
        }

        private void TcpClient_NotificationReceived(object? sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => _ = RefreshDashboardAsync()));
                }
                catch (InvalidOperationException ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Could not post Hospital Client dashboard refresh: " + ex.Message);
                }

                return;
            }

            _ = RefreshDashboardAsync();
        }

        private void ApplyConnectionState(string state)
        {
            dashboardPage1.SetConnectionState(state);
            if (state == "Connected")
            {
                _ = RefreshDashboardAsync();
            }
            else if (state is "Disconnected" or "Connection failed")
            {
                dashboardPage1.SetDashboardUnavailable(
                    state == "Disconnected"
                        ? "Server disconnected. Connect to refresh dashboard data."
                        : "Connection failed. Dashboard data is unavailable.");
            }
        }

        private async void RequestBloodPage_RequestSaved(object? sender, EventArgs e)
        {
            await RefreshDashboardAsync();
        }

        private async Task RefreshDashboardAsync()
        {
            bool lockTaken = false;
            try
            {
                await dashboardRefreshSemaphore.WaitAsync(lifetimeCancellation.Token);
                lockTaken = true;
                if (IsDisposed)
                {
                    return;
                }

                dashboardPage1.SetDashboardLoading();
                if (!tcpClient.IsConnected)
                {
                    dashboardPage1.SetDashboardUnavailable(
                        "Not connected to the server. Connect before refreshing dashboard data.");
                    return;
                }

                NetworkMessage response = await tcpClient.GetDashboardDataAsync(lifetimeCancellation.Token);
                if (response.Type != "DashboardResponse" || response.Success != true ||
                    response.TotalRequests == null || response.ApprovedRequests == null ||
                    response.RecentRequests == null)
                {
                    throw new InvalidOperationException(response.Message ?? "The server returned incomplete dashboard data.");
                }

                if (!IsDisposed)
                {
                    dashboardPage1.SetDashboardData(response);
                }
            }
            catch (OperationCanceledException) when (lifetimeCancellation.IsCancellationRequested)
            {
            }
            catch (Exception ex) when (ex is IOException or SocketException or InvalidOperationException or
                                       ObjectDisposedException or System.Text.Json.JsonException)
            {
                if (!IsDisposed)
                {
                    dashboardPage1.SetDashboardUnavailable("Dashboard refresh failed: " + ex.Message);
                }
            }
            finally
            {
                if (lockTaken)
                {
                    dashboardRefreshSemaphore.Release();
                }
            }
        }

        private void Mainform_Disposed(object? sender, EventArgs e)
        {
            lifetimeCancellation.Cancel();
            tcpClient.Dispose();
            lifetimeCancellation.Dispose();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            ShowPage(dashboardPage1, button1);
            await RefreshDashboardAsync();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowPage(requestBloodPage1, button4);
        }

        private void ShowPage(UserControl page, Button selectedButton)
        {
            dashboardPage1.Visible = page == dashboardPage1;
            requestBloodPage1.Visible = page == requestBloodPage1;
            page.BringToFront();

            foreach (Button button in new[] { button1, button4 })
            {
                button.BackColor = button == selectedButton
                    ? Color.FromArgb(49, 70, 95)
                    : Color.FromArgb(23, 44, 69);
            }
        }

        private void dashboardPage1_Load(object sender, EventArgs e)
        {

        }
    }
}
