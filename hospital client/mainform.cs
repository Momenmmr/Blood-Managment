using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Net.Sockets;

namespace hospital_client
{
    public partial class mainform : UserControl
    {
        private readonly HospitalTcpClient tcpClient = new();

        public mainform()
        {
            InitializeComponent();
            dashboardPage1.ConnectRequested += DashboardPage_ConnectRequested;
            dashboardPage1.SetConnectionState("Disconnected");
            tcpClient.ConnectionStateChanged += TcpClient_ConnectionStateChanged;
            requestBloodPage1.AttachTcpClient(tcpClient);
            Disposed += Mainform_Disposed;
            ShowPage(dashboardPage1, button1);
        }

        private async void DashboardPage_ConnectRequested(object? sender, EventArgs e)
        {
            try
            {
                await tcpClient.ConnectAsync(CancellationToken.None);
            }
            catch (Exception ex) when (ex is SocketException or IOException or TimeoutException or ObjectDisposedException)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(this, "Could not connect to the Blood Bank server: " + ex.Message,
                        "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                BeginInvoke(new Action(() => dashboardPage1.SetConnectionState(e.State)));
                return;
            }

            dashboardPage1.SetConnectionState(e.State);
        }

        private void Mainform_Disposed(object? sender, EventArgs e)
        {
            tcpClient.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowPage(dashboardPage1, button1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowPage(myRequestsPage1, button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowPage(requestBloodPage1, button4);
        }

        private void ShowPage(UserControl page, Button selectedButton)
        {
            dashboardPage1.Visible = page == dashboardPage1;
            requestBloodPage1.Visible = page == requestBloodPage1;
            myRequestsPage1.Visible = page == myRequestsPage1;
            page.BringToFront();

            foreach (Button button in new[] { button1, button3, button4 })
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
