
namespace Blood_Managment;

partial class NetworkServerForm
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel root = null!;
    private FlowLayoutPanel toolbar = null!;

    private Label lblPort = null!;
    private TextBox txtPort = null!;
    private Button btnStart = null!;
    private Button btnStop = null!;
    private Label lblStatusTitle = null!;
    private Label lblStatus = null!;

    private GroupBox clientsGroup = null!;
    private GroupBox logGroup = null!;

    private ListBox lstClients = null!;
    private ListBox lstLog = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        root = new TableLayoutPanel();
        toolbar = new FlowLayoutPanel();

        lblPort = new Label();
        txtPort = new TextBox();
        btnStart = new Button();
        btnStop = new Button();
        lblStatusTitle = new Label();
        lblStatus = new Label();

        clientsGroup = new GroupBox();
        logGroup = new GroupBox();

        lstClients = new ListBox();
        lstLog = new ListBox();

        root.SuspendLayout();
        toolbar.SuspendLayout();
        clientsGroup.SuspendLayout();
        logGroup.SuspendLayout();

        // FORM
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 243, 244);
        ClientSize = new Size(900, 600);
        MinimumSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Blood Bank Network Server";
        Font = new Font("Segoe UI", 9F);

        // MAIN LAYOUT
        root.ColumnCount = 1;
        root.RowCount = 3;
        root.Dock = DockStyle.Fill;
        root.Padding = new Padding(18);
        root.BackColor = Color.FromArgb(244, 243, 244);

        root.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100F));

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 55F));

        root.RowStyles.Add(
            new RowStyle(SizeType.Percent, 40F));

        root.RowStyles.Add(
            new RowStyle(SizeType.Percent, 60F));

        // TOOLBAR
        toolbar.Dock = DockStyle.Fill;
        toolbar.WrapContents = false;
        toolbar.AutoScroll = true;
        toolbar.Padding = new Padding(0, 5, 0, 5);
        toolbar.BackColor = Color.FromArgb(244, 243, 244);

        // PORT LABEL
        lblPort.Text = "Port:";
        lblPort.AutoSize = true;
        lblPort.Margin = new Padding(3, 9, 5, 3);
        lblPort.Anchor = AnchorStyles.Left;

        // PORT TEXTBOX
        txtPort.Text = "5050";
        txtPort.Width = 90;
        txtPort.Margin = new Padding(3, 3, 12, 3);

        // START BUTTON
        btnStart.Text = "Start Server";
        btnStart.Size = new Size(120, 32);
        btnStart.BackColor = Color.FromArgb(165, 42, 50);
        btnStart.ForeColor = Color.White;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.Padding = new Padding(8, 4, 8, 4);
        btnStart.Cursor = Cursors.Hand;
        btnStart.Margin = new Padding(3, 3, 8, 3);

        // STOP BUTTON
        btnStop.Text = "Stop Server";
        btnStop.Size = new Size(120, 32);
        btnStop.BackColor = Color.FromArgb(165, 42, 50);
        btnStop.ForeColor = Color.White;
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.FlatAppearance.BorderSize = 0;
        btnStop.Padding = new Padding(8, 4, 8, 4);
        btnStop.Cursor = Cursors.Hand;
        btnStop.Enabled = false;
        btnStop.Margin = new Padding(3, 3, 15, 3);

        // STATUS TITLE
        lblStatusTitle.Text = "Status:";
        lblStatusTitle.AutoSize = true;
        lblStatusTitle.Margin = new Padding(3, 9, 5, 3);

        // STATUS
        lblStatus.Text = "Stopped";
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.FromArgb(165, 42, 50);
        lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStatus.Margin = new Padding(3, 9, 3, 3);

        toolbar.Controls.AddRange(new Control[]
        {
            lblPort,
            txtPort,
            btnStart,
            btnStop,
            lblStatusTitle,
            lblStatus
        });

        // CONNECTED CLIENTS GROUP
        clientsGroup.Text = "Connected Clients";
        clientsGroup.Dock = DockStyle.Fill;
        clientsGroup.Padding = new Padding(10);
        clientsGroup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        clientsGroup.ForeColor = Color.FromArgb(35, 55, 75);
        clientsGroup.BackColor = Color.White;

        lstClients.Dock = DockStyle.Fill;
        lstClients.Font = new Font("Segoe UI", 9F);
        lstClients.BorderStyle = BorderStyle.None;
        lstClients.BackColor = Color.White;
        lstClients.ForeColor = Color.FromArgb(35, 55, 75);
        lstClients.IntegralHeight = false;

        clientsGroup.Controls.Add(lstClients);

        // SERVER ACTIVITY GROUP
        logGroup.Text = "Server Activity";
        logGroup.Dock = DockStyle.Fill;
        logGroup.Padding = new Padding(10);
        logGroup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        logGroup.ForeColor = Color.FromArgb(35, 55, 75);
        logGroup.BackColor = Color.White;

        lstLog.Dock = DockStyle.Fill;
        lstLog.Font = new Font("Segoe UI", 9F);
        lstLog.BorderStyle = BorderStyle.None;
        lstLog.BackColor = Color.White;
        lstLog.ForeColor = Color.FromArgb(35, 55, 75);
        lstLog.IntegralHeight = false;

        logGroup.Controls.Add(lstLog);

        // ADD CONTROLS TO MAIN LAYOUT
        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(clientsGroup, 0, 1);
        root.Controls.Add(logGroup, 0, 2);

        Controls.Add(root);

        root.ResumeLayout(false);
        toolbar.ResumeLayout(false);
        clientsGroup.ResumeLayout(false);
        logGroup.ResumeLayout(false);

        ResumeLayout(false);
    }
}