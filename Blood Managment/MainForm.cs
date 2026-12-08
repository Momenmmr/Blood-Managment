namespace Blood_Managment
{
    public partial class MainForm : Form
    {
        private readonly DashboardControl dashboardControl;
        private readonly DonorsControl donorsControl;
        private readonly InventoryControl inventoryControl;
        private readonly RequestsControl requestsControl;
        private readonly Button btnNetworkServer = new()
        {
            AccessibleName = "btnNetworkServer",
            BackColor = Color.FromArgb(165, 42, 50),
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0),
            ForeColor = Color.White,
            Location = new Point(8, 360),
            Name = "btnNetworkServer",
            Size = new Size(190, 42),
            Text = "Network Server",
            TextAlign = ContentAlignment.MiddleLeft,
            UseVisualStyleBackColor = false
        };
        private NetworkServerForm? networkServerForm;

        public MainForm()
        {
            InitializeComponent();

            dashboardControl = new DashboardControl
            {
                Dock = DockStyle.Fill
            };

            donorsControl = new DonorsControl
            {
                Dock = DockStyle.Fill
            };

            inventoryControl = new InventoryControl
            {
                Dock = DockStyle.Fill
            };

            requestsControl = new RequestsControl
            {
                Dock = DockStyle.Fill
            };

            button1.Click += btnDashboard_Click;
            button4.Click += btnDonors_Click;
            button3.Click += btnInventory_Click;
            button2.Click += btnRequests_Click;
            btnNetworkServer.FlatAppearance.BorderSize = 0;
            btnNetworkServer.FlatAppearance.MouseDownBackColor = Color.FromArgb(94, 21, 30);
            btnNetworkServer.FlatAppearance.MouseOverBackColor = Color.FromArgb(146, 48, 58);
            btnNetworkServer.Click += btnNetworkServer_Click;
            panel1.Controls.Add(btnNetworkServer);
            inventoryControl.LowStockCountChanged += InventoryControl_LowStockCountChanged;
            inventoryControl.LowStockMonitorError += InventoryControl_LowStockMonitorError;
            Shown += MainForm_Shown;
            FormClosing += MainForm_FormClosing;

            ShowPage(dashboardControl);
        }

        private async void btnDashboard_Click(object? sender, EventArgs e)
        {
            ShowPage(dashboardControl);
            await dashboardControl.RefreshDashboardAsync();
        }

        private async void btnDonors_Click(object? sender, EventArgs e)
        {
            ShowPage(donorsControl);
            await donorsControl.RefreshDonorsAsync();
        }

        private async void btnInventory_Click(object? sender, EventArgs e)
        {
            ShowPage(inventoryControl);
            await inventoryControl.RefreshInventoryAsync();
        }

        private async void btnRequests_Click(object? sender, EventArgs e)
        {
            ShowPage(requestsControl);
            await requestsControl.RefreshRequestsAsync();
        }

        private void ShowPage(UserControl page)
        {
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(page);
            page.Visible = true;
        }

        private void btnNetworkServer_Click(object? sender, EventArgs e)
        {
            if (networkServerForm is { IsDisposed: false })
            {
                networkServerForm.Activate();
                return;
            }

            networkServerForm = new NetworkServerForm();
            networkServerForm.FormClosed += (_, _) => networkServerForm = null;
            networkServerForm.Show(this);
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await dashboardControl.RefreshDashboardAsync();
        }

        private void MainForm_Shown(object? sender, EventArgs e)
        {
            inventoryControl.StartLowStockMonitor();
        }

        private bool closingAfterServerShutdown;

        private async void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (closingAfterServerShutdown || networkServerForm is not { IsDisposed: false })
            {
                inventoryControl.StopLowStockMonitor();
                return;
            }

            e.Cancel = true;
            if (!await networkServerForm.ShutdownAsync())
            {
                return;
            }

            networkServerForm.Close();
            closingAfterServerShutdown = true;
            Close();
        }

        private void InventoryControl_LowStockCountChanged(
            object? sender, InventoryControl.LowStockCountChangedEventArgs e)
        {
            dashboardControl.UpdateLowStockAlertCount(e.Count);
        }

        private void InventoryControl_LowStockMonitorError(
            object? sender, InventoryControl.LowStockMonitorErrorEventArgs e)
        {
            MessageBox.Show(
                this,
                "The low-stock monitor could not check inventory. It will retry automatically.\n\n" +
                e.Exception.Message,
                "Inventory Monitor Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}