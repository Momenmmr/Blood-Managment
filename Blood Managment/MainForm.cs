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

            dashboardControl.RefreshDashboard();
            ShowPage(dashboardControl);
        }

        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            dashboardControl.RefreshDashboard();
            ShowPage(dashboardControl);
        }

        private void btnDonors_Click(object? sender, EventArgs e)
        {
            donorsControl.RefreshDonors();
            ShowPage(donorsControl);
        }

        private void btnInventory_Click(object? sender, EventArgs e)
        {
            inventoryControl.RefreshInventory();
            ShowPage(inventoryControl);
        }

        private void btnRequests_Click(object? sender, EventArgs e)
        {
            requestsControl.RefreshRequests();
            ShowPage(requestsControl);
        }

        private void ShowPage(UserControl page)
        {
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(page);
            page.Visible = true;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}