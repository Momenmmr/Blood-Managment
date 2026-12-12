using Blood_Managment.Reports;

namespace Blood_Managment
{
    public partial class MainForm : Form
    {
        private readonly DashboardControl dashboardControl;
        private readonly DonorsControl donorsControl;
        private readonly InventoryControl inventoryControl;
        private readonly RequestsControl requestsControl;
        private readonly ReportsControl reportsControl;

        private NetworkServerForm? networkServerForm;
        private bool closingAfterServerShutdown;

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
            donorsControl.DonorDataChanged += DonorsControl_DonorDataChanged;
            donorsControl.InventoryDataChanged += DonorsControl_InventoryDataChanged;

            inventoryControl = new InventoryControl
            {
                Dock = DockStyle.Fill
            };

            requestsControl = new RequestsControl
            {
                Dock = DockStyle.Fill
            };
            requestsControl.RequestDataChanged += RequestsControl_RequestDataChanged;

            reportsControl = new ReportsControl
            {
                Dock = DockStyle.Fill
            };

            button1.Click += btnDashboard_Click;
            button4.Click += btnDonors_Click;
            button3.Click += btnInventory_Click;
            button2.Click += btnRequests_Click;

            btnNetworkServer.Click += btnNetworkServer_Click;
            btnReports.Click += btnReports_Click;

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

        private void btnReports_Click(object? sender, EventArgs e)
        {
            ShowPage(reportsControl);
        }

        private void ShowPage(UserControl page)
        {
            foreach (Control control in pnlContent.Controls)
            {
                if (control is ReportsControl reports)
                {
                    reports.DeactivatePage();
                }
            }

            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(page);
            page.Visible = true;

            if (page is ReportsControl reportsPage)
            {
                reportsPage.ActivatePage();
            }
        }

        private void btnNetworkServer_Click(object? sender, EventArgs e)
        {
            if (networkServerForm is { IsDisposed: false })
            {
                networkServerForm.Activate();
                return;
            }

            networkServerForm = new NetworkServerForm();
            networkServerForm.BloodRequestProcessed += NetworkServerForm_BloodRequestProcessed;

            networkServerForm.FormClosed += (_, _) =>
            {
                networkServerForm = null;
            };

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

        private async void MainForm_FormClosing(
            object? sender,
            FormClosingEventArgs e)
        {
            if (closingAfterServerShutdown ||
                networkServerForm is not { IsDisposed: false })
            {
                inventoryControl.StopLowStockMonitor();
                reportsControl.DeactivatePage();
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

        private async void DonorsControl_DonorDataChanged(object? sender, EventArgs e)
        {
            await dashboardControl.RefreshDashboardAsync();
            await reportsControl.RefreshDataAsync();
        }

        private async void DonorsControl_InventoryDataChanged(object? sender, EventArgs e)
        {
            await inventoryControl.RefreshInventoryAsync();
            await dashboardControl.RefreshDashboardAsync();
            await reportsControl.RefreshDataAsync();
        }

        private async void NetworkServerForm_BloodRequestProcessed(object? sender, EventArgs e)
        {
            await requestsControl.RefreshRequestsAsync();
            await inventoryControl.RefreshInventoryAsync();
            await dashboardControl.RefreshDashboardAsync();
            await reportsControl.RefreshDataAsync();
        }

        private async void RequestsControl_RequestDataChanged(object? sender, EventArgs e)
        {
            await dashboardControl.RefreshDashboardAsync();
            await reportsControl.RefreshDataAsync();
        }

        private void InventoryControl_LowStockCountChanged(
            object? sender,
            InventoryControl.LowStockCountChangedEventArgs e)
        {
            dashboardControl.UpdateLowStockAlertCount(e.Count);
        }

        private void InventoryControl_LowStockMonitorError(
            object? sender,
            InventoryControl.LowStockMonitorErrorEventArgs e)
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