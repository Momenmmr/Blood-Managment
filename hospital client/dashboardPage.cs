using BloodBank.Networking;

namespace hospital_client
{
    public partial class dashboardPage : UserControl
    {
        public dashboardPage()
        {
            InitializeComponent();
            SetConnectionState("Disconnected");
        }

        public event EventHandler? CreateRequestClicked;
        public event EventHandler? ConnectRequested;

        public void SetDashboardLoading()
        {
            SetDashboardValues("—", "—", "");
            lblWaiting.Text = "Loading...";
            lblWaiting.Visible = true;
        }

        public void SetDashboardUnavailable(string message)
        {
            SetDashboardValues("—", "—", "");
            lblWaiting.Text = message;
            lblWaiting.Visible = true;
        }

        public void SetDashboardData(NetworkMessage response)
        {
            string recentRequests = response.RecentRequests is { Count: > 0 } requests
                ? string.Join(Environment.NewLine, requests.Select(request =>
                    $"#{request.RequestId} | {request.PatientName} | {request.BloodType} | " +
                    $"{request.UnitsRequired} units | {request.Priority} | {request.Status} | " +
                    request.RequestDate.ToString("yyyy-MM-dd")))
                : "No recent requests.";

            SetDashboardValues(
                response.TotalRequests?.ToString() ?? "0",
                response.ApprovedRequests?.ToString() ?? "0",
                recentRequests);
            lblWaiting.Visible = false;
        }

        private void SetDashboardValues(string totalRequests, string approvedRequests, string recentRequests)
        {
            if (InvokeRequired && IsHandleCreated)
            {
                BeginInvoke(new Action(() => SetDashboardValues(totalRequests, approvedRequests, recentRequests)));
                return;
            }

            lblTotalRequests.Text = totalRequests;
            lblApproved.Text = approvedRequests;
            lblRecentDescription.AutoSize = false;
            lblRecentDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            lblRecentDescription.Location = new Point(14, 50);
            lblRecentDescription.Size = new Size(
                Math.Max(0, pnlRecentRequests.ClientSize.Width - 28),
                Math.Max(0, pnlRecentRequests.ClientSize.Height - 58));
            lblRecentDescription.Text = recentRequests;
        }

        public void SetConnectionState(string state)
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            if (InvokeRequired && IsHandleCreated)
            {
                BeginInvoke(new Action(() => SetConnectionState(state)));
                return;
            }

            lblConnectionStatus.Text = state;
            bool isConnected = state == "Connected";
            bool isDisconnected = state is "Disconnected" or "Connection failed";
            btnConnect.Enabled = isConnected || isDisconnected;
            btnConnect.Text = state switch
            {
                "Connected" => "Disconnect",
                "Connecting..." => "Connecting...",
                "Disconnecting..." => "Disconnecting...",
                _ => "Connect"
            };

            if (isConnected)
            {
                lblConnectionStatus.BackColor = Color.FromArgb(218, 245, 229);
                lblConnectionStatus.ForeColor = Color.FromArgb(0, 139, 62);
            }
            else if (isDisconnected)
            {
                lblConnectionStatus.BackColor = Color.FromArgb(248, 229, 231);
                lblConnectionStatus.ForeColor = Color.FromArgb(190, 30, 30);
            }
        }

        private void btnCreateRequest_Click(object sender, EventArgs e)
        {
            CreateRequestClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            ConnectRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
