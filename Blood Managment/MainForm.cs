namespace Blood_Managment
{
    public partial class MainForm : Form
    {
        private readonly DashboardControl dashboardControl;
        private readonly DonorsControl donorsControl;
        private readonly InventoryControl inventoryControl;
        private readonly RequestsControl requestsControl;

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

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await dashboardControl.RefreshDashboardAsync();
        }

        private void MainForm_Shown(object? sender, EventArgs e)
        {
            inventoryControl.StartLowStockMonitor();
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            inventoryControl.StopLowStockMonitor();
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