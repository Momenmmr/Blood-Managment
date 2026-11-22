namespace Blood_Managment
{
    public partial class MainForm : Form
    {
        private readonly DashboardControl dashboardControl;
        private readonly DonorsControl donorsControl;

        public MainForm()
        {
            InitializeComponent();

            dashboardControl = new DashboardControl
            {
                Dock = DockStyle.Fill,
                Visible = true
            };
            donorsControl = new DonorsControl
            {
                Dock = DockStyle.Fill,
                Visible = true
            };

            button1.Click += btnDashboard_Click;
            button4.Click += btnDonors_Click;

            ShowPage(dashboardControl);
            pnlContent.Visible = true;
            pnlContent.BringToFront();
            panel1.BringToFront();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(dashboardControl);
        }

        private void btnDonors_Click(object sender, EventArgs e)
        {
            ShowPage(donorsControl);
        }

        private void ShowPage(UserControl page)
        {
            pnlContent.Controls.Clear();
            pnlContent.Visible = true;
            pnlContent.Controls.Add(page);
            page.Dock = DockStyle.Fill;
            page.Visible = true;
            page.BringToFront();
            pnlContent.BringToFront();
            panel1.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
