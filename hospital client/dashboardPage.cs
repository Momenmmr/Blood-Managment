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
            btnConnect.Enabled = state is "Disconnected" or "Connection failed";
            btnConnect.Text = state == "Connected" ? "Connected" : "Connect";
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
