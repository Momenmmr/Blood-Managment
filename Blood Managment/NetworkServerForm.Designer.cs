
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
        root = new TableLayoutPanel();
        toolbar = new FlowLayoutPanel();
        lblPort = new Label();
        txtPort = new TextBox();
        btnStart = new Button();
        btnStop = new Button();
        lblStatusTitle = new Label();
        lblStatus = new Label();
        clientsGroup = new GroupBox();
        lstClients = new ListBox();
        logGroup = new GroupBox();
        lstLog = new ListBox();
        root.SuspendLayout();
        toolbar.SuspendLayout();
        clientsGroup.SuspendLayout();
        logGroup.SuspendLayout();
        SuspendLayout();
        // 
        // root
        // 
        root.BackColor = Color.FromArgb(244, 243, 244);
        root.ColumnCount = 1;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(clientsGroup, 0, 1);
        root.Controls.Add(logGroup, 0, 2);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(0, 0);
        root.Margin = new Padding(3, 4, 3, 4);
        root.Name = "root";
        root.Padding = new Padding(21, 24, 21, 24);
        root.RowCount = 3;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        root.Size = new Size(1029, 800);
        root.TabIndex = 0;
        root.Paint += root_Paint;
        // 
        // toolbar
        // 
        toolbar.AutoScroll = true;
        toolbar.BackColor = Color.FromArgb(244, 243, 244);
        toolbar.Controls.Add(lblPort);
        toolbar.Controls.Add(txtPort);
        toolbar.Controls.Add(btnStart);
        toolbar.Controls.Add(btnStop);
        toolbar.Controls.Add(lblStatusTitle);
        toolbar.Controls.Add(lblStatus);
        toolbar.Dock = DockStyle.Fill;
        toolbar.Location = new Point(24, 28);
        toolbar.Margin = new Padding(3, 4, 3, 4);
        toolbar.Name = "toolbar";
        toolbar.Padding = new Padding(0, 7, 0, 7);
        toolbar.Size = new Size(981, 65);
        toolbar.TabIndex = 0;
        toolbar.WrapContents = false;
        // 
        // lblPort
        // 
        lblPort.Anchor = AnchorStyles.Left;
        lblPort.AutoSize = true;
        lblPort.Location = new Point(3, 26);
        lblPort.Margin = new Padding(3, 12, 6, 4);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(38, 20);
        lblPort.TabIndex = 0;
        lblPort.Text = "Port:";
        // 
        // txtPort
        // 
        txtPort.Location = new Point(50, 11);
        txtPort.Margin = new Padding(3, 4, 14, 4);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(102, 27);
        txtPort.TabIndex = 1;
        txtPort.Text = "5050";
        // 
        // btnStart
        // 
        btnStart.BackColor = Color.FromArgb(165, 42, 50);
        btnStart.Cursor = Cursors.Hand;
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(169, 11);
        btnStart.Margin = new Padding(3, 4, 9, 4);
        btnStart.Name = "btnStart";
        btnStart.Padding = new Padding(9, 5, 9, 5);
        btnStart.Size = new Size(137, 43);
        btnStart.TabIndex = 2;
        btnStart.Text = "Start Server";
        btnStart.UseVisualStyleBackColor = false;
        // 
        // btnStop
        // 
        btnStop.BackColor = Color.FromArgb(165, 42, 50);
        btnStop.Cursor = Cursors.Hand;
        btnStop.Enabled = false;
        btnStop.FlatAppearance.BorderSize = 0;
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.ForeColor = Color.White;
        btnStop.Location = new Point(318, 11);
        btnStop.Margin = new Padding(3, 4, 17, 4);
        btnStop.Name = "btnStop";
        btnStop.Padding = new Padding(9, 5, 9, 5);
        btnStop.Size = new Size(137, 43);
        btnStop.TabIndex = 3;
        btnStop.Text = "Stop Server";
        btnStop.UseVisualStyleBackColor = false;
        // 
        // lblStatusTitle
        // 
        lblStatusTitle.AutoSize = true;
        lblStatusTitle.Location = new Point(475, 19);
        lblStatusTitle.Margin = new Padding(3, 12, 6, 4);
        lblStatusTitle.Name = "lblStatusTitle";
        lblStatusTitle.Size = new Size(52, 20);
        lblStatusTitle.TabIndex = 4;
        lblStatusTitle.Text = "Status:";
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(165, 42, 50);
        lblStatus.Location = new Point(536, 19);
        lblStatus.Margin = new Padding(3, 12, 3, 4);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(67, 20);
        lblStatus.TabIndex = 5;
        lblStatus.Text = "Stopped";
        // 
        // clientsGroup
        // 
        clientsGroup.BackColor = Color.White;
        clientsGroup.Controls.Add(lstClients);
        clientsGroup.Dock = DockStyle.Fill;
        clientsGroup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        clientsGroup.ForeColor = Color.FromArgb(35, 55, 75);
        clientsGroup.Location = new Point(24, 101);
        clientsGroup.Margin = new Padding(3, 4, 3, 4);
        clientsGroup.Name = "clientsGroup";
        clientsGroup.Padding = new Padding(11, 13, 11, 13);
        clientsGroup.Size = new Size(981, 263);
        clientsGroup.TabIndex = 1;
        clientsGroup.TabStop = false;
        clientsGroup.Text = "Connected Clients";
        // 
        // lstClients
        // 
        lstClients.BackColor = Color.White;
        lstClients.BorderStyle = BorderStyle.None;
        lstClients.Dock = DockStyle.Fill;
        lstClients.Font = new Font("Segoe UI", 9F);
        lstClients.ForeColor = Color.FromArgb(35, 55, 75);
        lstClients.IntegralHeight = false;
        lstClients.Location = new Point(11, 33);
        lstClients.Margin = new Padding(3, 4, 3, 4);
        lstClients.Name = "lstClients";
        lstClients.Size = new Size(959, 217);
        lstClients.TabIndex = 0;
        // 
        // logGroup
        // 
        logGroup.BackColor = Color.White;
        logGroup.Controls.Add(lstLog);
        logGroup.Dock = DockStyle.Fill;
        logGroup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        logGroup.ForeColor = Color.FromArgb(35, 55, 75);
        logGroup.Location = new Point(24, 372);
        logGroup.Margin = new Padding(3, 4, 3, 4);
        logGroup.Name = "logGroup";
        logGroup.Padding = new Padding(11, 13, 11, 13);
        logGroup.Size = new Size(981, 400);
        logGroup.TabIndex = 2;
        logGroup.TabStop = false;
        logGroup.Text = "Server Activity";
        // 
        // lstLog
        // 
        lstLog.BackColor = Color.White;
        lstLog.BorderStyle = BorderStyle.None;
        lstLog.Dock = DockStyle.Fill;
        lstLog.Font = new Font("Segoe UI", 9F);
        lstLog.ForeColor = Color.FromArgb(35, 55, 75);
        lstLog.IntegralHeight = false;
        lstLog.Location = new Point(11, 33);
        lstLog.Margin = new Padding(3, 4, 3, 4);
        lstLog.Name = "lstLog";
        lstLog.Size = new Size(959, 354);
        lstLog.TabIndex = 0;
        // 
        // NetworkServerForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 243, 244);
        ClientSize = new Size(1029, 800);
        Controls.Add(root);
        Font = new Font("Segoe UI", 9F);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(912, 651);
        Name = "NetworkServerForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Blood Bank Network Server";
        Load += NetworkServerForm_Load;
        root.ResumeLayout(false);
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        clientsGroup.ResumeLayout(false);
        logGroup.ResumeLayout(false);
        ResumeLayout(false);
    }
}