
using Blood_Managment.Reports;

namespace Blood_Managment
{
    public partial class MainForm : Form
    {
        private readonly DashboardControl dashboardControl;
        private readonly DonorsControl donorsControl;
        private readonly InventoryControl inventoryControl;
        private readonly RequestsControl requestsControl;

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

            inventoryControl = new InventoryControl
            {
                Dock = DockStyle.Fill
            };

            requestsControl = new RequestsControl
            {
                Dock = DockStyle.Fill
            };

            // Navigation events
            button1.Click += btnDashboard_Click;
            button4.Click += btnDonors_Click;
            button3.Click += btnInventory_Click;
            button2.Click += btnRequests_Click;

            // Network Server and Reports events
            btnNetworkServer.Click += btnNetworkServer_Click;
            btnReports.Click += btnReports_Click;

            // Inventory monitoring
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

            networkServerForm.FormClosed += (_, _) =>
            {
                networkServerForm = null;
            };

            networkServerForm.Show(this);
        }

        private async void btnReports_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new()
            {
                AddExtension = true,
                DefaultExt = "pdf",
                FileName = $"BloodBank_Report_{DateTime.Now:yyyy-MM-dd}.pdf",
                Filter = "PDF report (*.pdf)|*.pdf",
                OverwritePrompt = true,
                Title = "Export Blood Bank Report"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            btnReports.Enabled = false;

            try
            {
                BloodBankReportData report =
                    await new BloodBankReportDataService().LoadLatestAsync();

                await new BloodBankPdfReportService().SaveAsync(
                    report,
                    dialog.FileName);

                MessageBox.Show(
                    this,
                    $"The report was saved successfully to:\n{dialog.FileName}",
                    "Report Exported",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "The report could not be created.\n\n" + ex.Message,
                    "Report Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnReports.Enabled = true;
            }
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
