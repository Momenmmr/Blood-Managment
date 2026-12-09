namespace Hospital_Client;

partial class DashboardControl
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tableDashboardLayout = null!;
    private Panel panelHeader = null!;
    private Label lblDashboardTitle = null!;
    private Label lblDashboardSubtitle = null!;
    private Button btnRefresh = null!;
    private Panel panelStatistics = null!;
    private TableLayoutPanel tableLayoutStatistics = null!;
    private Panel cardTotalRequests = null!;
    private Panel cardApproved = null!;
    private Panel cardDeclined = null!;
    private Panel cardPending = null!;
    private Panel accentTotalRequests = null!;
    private Panel accentApproved = null!;
    private Panel accentDeclined = null!;
    private Panel accentPending = null!;
    private Label lblTotalRequestsTitle = null!;
    private Label lblApprovedTitle = null!;
    private Label lblDeclinedTitle = null!;
    private Label lblPendingTitle = null!;
    private Label lblTotalRequestsValue = null!;
    private Label lblApprovedValue = null!;
    private Label lblDeclinedValue = null!;
    private Label lblPendingValue = null!;
    private Panel panelRecentRequestsHeader = null!;
    private Label lblRecentRequests = null!;
    private Button btnCreateRequest = null!;
    private Panel panelRequestsTable = null!;
    private DataGridView dgvRecentRequests = null!;
    private DataGridViewTextBoxColumn colRequestID = null!;
    private DataGridViewTextBoxColumn colPatientName = null!;
    private DataGridViewTextBoxColumn colBloodType = null!;
    private DataGridViewTextBoxColumn colUnits = null!;
    private DataGridViewTextBoxColumn colPriority = null!;
    private DataGridViewTextBoxColumn colStatus = null!;
    private DataGridViewTextBoxColumn colRequestDate = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        panelHeader = new Panel();
        lblDashboardTitle = new Label();
        lblDashboardSubtitle = new Label();
        btnRefresh = new Button();
        panelStatistics = new Panel();
        tableLayoutStatistics = new TableLayoutPanel();
        cardTotalRequests = new Panel();
        accentTotalRequests = new Panel();
        lblTotalRequestsTitle = new Label();
        lblTotalRequestsValue = new Label();
        cardApproved = new Panel();
        accentApproved = new Panel();
        lblApprovedTitle = new Label();
        lblApprovedValue = new Label();
        cardDeclined = new Panel();
        accentDeclined = new Panel();
        lblDeclinedTitle = new Label();
        lblDeclinedValue = new Label();
        cardPending = new Panel();
        accentPending = new Panel();
        lblPendingTitle = new Label();
        lblPendingValue = new Label();
        panelRecentRequestsHeader = new Panel();
        lblRecentRequests = new Label();
        btnCreateRequest = new Button();
        panelRequestsTable = new Panel();
        dgvRecentRequests = new DataGridView();
        colRequestID = new DataGridViewTextBoxColumn();
        colPatientName = new DataGridViewTextBoxColumn();
        colBloodType = new DataGridViewTextBoxColumn();
        colUnits = new DataGridViewTextBoxColumn();
        colPriority = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colRequestDate = new DataGridViewTextBoxColumn();
        tableDashboardLayout = new TableLayoutPanel();
        panelHeader.SuspendLayout();
        panelStatistics.SuspendLayout();
        tableLayoutStatistics.SuspendLayout();
        cardTotalRequests.SuspendLayout();
        cardApproved.SuspendLayout();
        cardDeclined.SuspendLayout();
        cardPending.SuspendLayout();
        panelRecentRequestsHeader.SuspendLayout();
        panelRequestsTable.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRecentRequests).BeginInit();
        tableDashboardLayout.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.FromArgb(243, 245, 249);
        panelHeader.Controls.Add(lblDashboardTitle);
        panelHeader.Controls.Add(lblDashboardSubtitle);
        panelHeader.Controls.Add(btnRefresh);
        panelHeader.Dock = DockStyle.Fill;
        panelHeader.Margin = new Padding(0, 0, 0, 12);
        panelHeader.Name = "panelHeader";
        panelHeader.TabIndex = 0;
        // 
        // lblDashboardTitle
        // 
        lblDashboardTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDashboardTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point);
        lblDashboardTitle.ForeColor = Color.FromArgb(23, 43, 67);
        lblDashboardTitle.Location = new Point(0, 0);
        lblDashboardTitle.Name = "lblDashboardTitle";
        lblDashboardTitle.Size = new Size(720, 36);
        lblDashboardTitle.TabIndex = 0;
        lblDashboardTitle.Text = "Dashboard";
        lblDashboardTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDashboardSubtitle
        // 
        lblDashboardSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDashboardSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblDashboardSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblDashboardSubtitle.Location = new Point(0, 40);
        lblDashboardSubtitle.Name = "lblDashboardSubtitle";
        lblDashboardSubtitle.Size = new Size(720, 24);
        lblDashboardSubtitle.TabIndex = 1;
        lblDashboardSubtitle.Text = "Welcome to the BloodLink Hospital Portal.";
        lblDashboardSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.BackColor = Color.White;
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnRefresh.FlatAppearance.BorderSize = 1;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnRefresh.ForeColor = Color.FromArgb(24, 48, 71);
        btnRefresh.Location = new Point(850, 20);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(126, 38);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "↻  Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        // 
        // panelStatistics
        // 
        panelStatistics.BackColor = Color.FromArgb(243, 245, 249);
        panelStatistics.Controls.Add(tableLayoutStatistics);
        panelStatistics.Dock = DockStyle.Fill;
        panelStatistics.Margin = new Padding(0, 0, 0, 14);
        panelStatistics.Name = "panelStatistics";
        panelStatistics.TabIndex = 1;
        // 
        // tableLayoutStatistics
        // 
        tableLayoutStatistics.ColumnCount = 4;
        tableLayoutStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableLayoutStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableLayoutStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableLayoutStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tableLayoutStatistics.Controls.Add(cardTotalRequests, 0, 0);
        tableLayoutStatistics.Controls.Add(cardApproved, 1, 0);
        tableLayoutStatistics.Controls.Add(cardDeclined, 2, 0);
        tableLayoutStatistics.Controls.Add(cardPending, 3, 0);
        tableLayoutStatistics.Dock = DockStyle.Fill;
        tableLayoutStatistics.Margin = new Padding(0);
        tableLayoutStatistics.Name = "tableLayoutStatistics";
        tableLayoutStatistics.RowCount = 1;
        tableLayoutStatistics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableLayoutStatistics.TabIndex = 0;
        // 
        // cardTotalRequests
        // 
        cardTotalRequests.BackColor = Color.White;
        cardTotalRequests.BorderStyle = BorderStyle.FixedSingle;
        cardTotalRequests.Controls.Add(lblTotalRequestsTitle);
        cardTotalRequests.Controls.Add(lblTotalRequestsValue);
        cardTotalRequests.Controls.Add(accentTotalRequests);
        cardTotalRequests.Dock = DockStyle.Fill;
        cardTotalRequests.Margin = new Padding(6, 0, 6, 0);
        cardTotalRequests.Name = "cardTotalRequests";
        cardTotalRequests.TabIndex = 0;
        // 
        // accentTotalRequests
        // 
        accentTotalRequests.BackColor = Color.FromArgb(185, 28, 43);
        accentTotalRequests.Dock = DockStyle.Left;
        accentTotalRequests.Name = "accentTotalRequests";
        accentTotalRequests.Size = new Size(5, 130);
        accentTotalRequests.TabIndex = 0;
        // 
        // lblTotalRequestsTitle
        // 
        lblTotalRequestsTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTotalRequestsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblTotalRequestsTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblTotalRequestsTitle.Location = new Point(24, 16);
        lblTotalRequestsTitle.Name = "lblTotalRequestsTitle";
        lblTotalRequestsTitle.Size = new Size(194, 24);
        lblTotalRequestsTitle.TabIndex = 1;
        lblTotalRequestsTitle.Text = "Total Requests";
        lblTotalRequestsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTotalRequestsValue
        // 
        lblTotalRequestsValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTotalRequestsValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold, GraphicsUnit.Point);
        lblTotalRequestsValue.ForeColor = Color.FromArgb(185, 28, 43);
        lblTotalRequestsValue.Location = new Point(24, 47);
        lblTotalRequestsValue.Name = "lblTotalRequestsValue";
        lblTotalRequestsValue.Size = new Size(194, 62);
        lblTotalRequestsValue.TabIndex = 2;
        lblTotalRequestsValue.Text = "0";
        lblTotalRequestsValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cardApproved
        // 
        cardApproved.BackColor = Color.White;
        cardApproved.BorderStyle = BorderStyle.FixedSingle;
        cardApproved.Controls.Add(lblApprovedTitle);
        cardApproved.Controls.Add(lblApprovedValue);
        cardApproved.Controls.Add(accentApproved);
        cardApproved.Dock = DockStyle.Fill;
        cardApproved.Margin = new Padding(6, 0, 6, 0);
        cardApproved.Name = "cardApproved";
        cardApproved.TabIndex = 1;
        // 
        // accentApproved
        // 
        accentApproved.BackColor = Color.FromArgb(21, 128, 61);
        accentApproved.Dock = DockStyle.Left;
        accentApproved.Name = "accentApproved";
        accentApproved.Size = new Size(5, 130);
        accentApproved.TabIndex = 0;
        // 
        // lblApprovedTitle
        // 
        lblApprovedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblApprovedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblApprovedTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblApprovedTitle.Location = new Point(24, 16);
        lblApprovedTitle.Name = "lblApprovedTitle";
        lblApprovedTitle.Size = new Size(194, 24);
        lblApprovedTitle.TabIndex = 1;
        lblApprovedTitle.Text = "Approved";
        lblApprovedTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblApprovedValue
        // 
        lblApprovedValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblApprovedValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold, GraphicsUnit.Point);
        lblApprovedValue.ForeColor = Color.FromArgb(21, 128, 61);
        lblApprovedValue.Location = new Point(24, 47);
        lblApprovedValue.Name = "lblApprovedValue";
        lblApprovedValue.Size = new Size(194, 62);
        lblApprovedValue.TabIndex = 2;
        lblApprovedValue.Text = "0";
        lblApprovedValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cardDeclined
        // 
        cardDeclined.BackColor = Color.White;
        cardDeclined.BorderStyle = BorderStyle.FixedSingle;
        cardDeclined.Controls.Add(lblDeclinedTitle);
        cardDeclined.Controls.Add(lblDeclinedValue);
        cardDeclined.Controls.Add(accentDeclined);
        cardDeclined.Dock = DockStyle.Fill;
        cardDeclined.Margin = new Padding(6, 0, 6, 0);
        cardDeclined.Name = "cardDeclined";
        cardDeclined.TabIndex = 2;
        // 
        // accentDeclined
        // 
        accentDeclined.BackColor = Color.FromArgb(220, 38, 38);
        accentDeclined.Dock = DockStyle.Left;
        accentDeclined.Name = "accentDeclined";
        accentDeclined.Size = new Size(5, 130);
        accentDeclined.TabIndex = 0;
        // 
        // lblDeclinedTitle
        // 
        lblDeclinedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDeclinedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblDeclinedTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblDeclinedTitle.Location = new Point(24, 16);
        lblDeclinedTitle.Name = "lblDeclinedTitle";
        lblDeclinedTitle.Size = new Size(194, 24);
        lblDeclinedTitle.TabIndex = 1;
        lblDeclinedTitle.Text = "Declined";
        lblDeclinedTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDeclinedValue
        // 
        lblDeclinedValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDeclinedValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold, GraphicsUnit.Point);
        lblDeclinedValue.ForeColor = Color.FromArgb(220, 38, 38);
        lblDeclinedValue.Location = new Point(24, 47);
        lblDeclinedValue.Name = "lblDeclinedValue";
        lblDeclinedValue.Size = new Size(194, 62);
        lblDeclinedValue.TabIndex = 2;
        lblDeclinedValue.Text = "0";
        lblDeclinedValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cardPending
        // 
        cardPending.BackColor = Color.White;
        cardPending.BorderStyle = BorderStyle.FixedSingle;
        cardPending.Controls.Add(lblPendingTitle);
        cardPending.Controls.Add(lblPendingValue);
        cardPending.Controls.Add(accentPending);
        cardPending.Dock = DockStyle.Fill;
        cardPending.Margin = new Padding(6, 0, 6, 0);
        cardPending.Name = "cardPending";
        cardPending.TabIndex = 3;
        // 
        // accentPending
        // 
        accentPending.BackColor = Color.FromArgb(234, 179, 8);
        accentPending.Dock = DockStyle.Left;
        accentPending.Name = "accentPending";
        accentPending.Size = new Size(5, 130);
        accentPending.TabIndex = 0;
        // 
        // lblPendingTitle
        // 
        lblPendingTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblPendingTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblPendingTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblPendingTitle.Location = new Point(24, 16);
        lblPendingTitle.Name = "lblPendingTitle";
        lblPendingTitle.Size = new Size(194, 24);
        lblPendingTitle.TabIndex = 1;
        lblPendingTitle.Text = "Pending";
        lblPendingTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblPendingValue
        // 
        lblPendingValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblPendingValue.Font = new Font("Segoe UI", 27F, FontStyle.Bold, GraphicsUnit.Point);
        lblPendingValue.ForeColor = Color.FromArgb(234, 179, 8);
        lblPendingValue.Location = new Point(24, 47);
        lblPendingValue.Name = "lblPendingValue";
        lblPendingValue.Size = new Size(194, 62);
        lblPendingValue.TabIndex = 2;
        lblPendingValue.Text = "0";
        lblPendingValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // panelRecentRequestsHeader
        // 
        panelRecentRequestsHeader.BackColor = Color.FromArgb(243, 245, 249);
        panelRecentRequestsHeader.Controls.Add(lblRecentRequests);
        panelRecentRequestsHeader.Controls.Add(btnCreateRequest);
        panelRecentRequestsHeader.Dock = DockStyle.Fill;
        panelRecentRequestsHeader.Margin = new Padding(0, 0, 0, 8);
        panelRecentRequestsHeader.Name = "panelRecentRequestsHeader";
        panelRecentRequestsHeader.TabIndex = 2;
        // 
        // lblRecentRequests
        // 
        lblRecentRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        lblRecentRequests.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
        lblRecentRequests.ForeColor = Color.FromArgb(23, 43, 67);
        lblRecentRequests.Location = new Point(0, 0);
        lblRecentRequests.Name = "lblRecentRequests";
        lblRecentRequests.Size = new Size(260, 50);
        lblRecentRequests.TabIndex = 0;
        lblRecentRequests.Text = "Recent Requests";
        lblRecentRequests.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnCreateRequest
        // 
        btnCreateRequest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCreateRequest.BackColor = Color.FromArgb(185, 28, 43);
        btnCreateRequest.FlatAppearance.BorderSize = 0;
        btnCreateRequest.FlatStyle = FlatStyle.Flat;
        btnCreateRequest.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnCreateRequest.ForeColor = Color.White;
        btnCreateRequest.Location = new Point(744, 9);
        btnCreateRequest.Name = "btnCreateRequest";
        btnCreateRequest.Size = new Size(232, 38);
        btnCreateRequest.TabIndex = 1;
        btnCreateRequest.Text = "+  Create New Blood Request";
        btnCreateRequest.UseVisualStyleBackColor = false;
        // 
        // panelRequestsTable
        // 
        panelRequestsTable.BackColor = Color.White;
        panelRequestsTable.BorderStyle = BorderStyle.FixedSingle;
        panelRequestsTable.Controls.Add(dgvRecentRequests);
        panelRequestsTable.Dock = DockStyle.Fill;
        panelRequestsTable.Margin = new Padding(0);
        panelRequestsTable.Name = "panelRequestsTable";
        panelRequestsTable.Padding = new Padding(1);
        panelRequestsTable.TabIndex = 3;
        // 
        // dgvRecentRequests
        // 
        dgvRecentRequests.AllowUserToAddRows = false;
        dgvRecentRequests.AllowUserToDeleteRows = false;
        dgvRecentRequests.AllowUserToResizeRows = false;
        dgvRecentRequests.AutoGenerateColumns = false;
        dgvRecentRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRecentRequests.BackgroundColor = Color.White;
        dgvRecentRequests.BorderStyle = BorderStyle.None;
        dgvRecentRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvRecentRequests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvRecentRequests.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvRecentRequests.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 48, 71);
        dgvRecentRequests.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        dgvRecentRequests.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvRecentRequests.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(24, 48, 71);
        dgvRecentRequests.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        dgvRecentRequests.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        dgvRecentRequests.ColumnHeadersHeight = 42;
        dgvRecentRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvRecentRequests.Columns.AddRange(new DataGridViewColumn[] { colRequestID, colPatientName, colBloodType, colUnits, colPriority, colStatus, colRequestDate });
        dgvRecentRequests.DefaultCellStyle.BackColor = Color.White;
        dgvRecentRequests.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        dgvRecentRequests.DefaultCellStyle.ForeColor = Color.FromArgb(23, 43, 67);
        dgvRecentRequests.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 241, 247);
        dgvRecentRequests.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 43, 67);
        dgvRecentRequests.Dock = DockStyle.Fill;
        dgvRecentRequests.EnableHeadersVisualStyles = false;
        dgvRecentRequests.GridColor = Color.FromArgb(226, 232, 240);
        dgvRecentRequests.MultiSelect = false;
        dgvRecentRequests.Name = "dgvRecentRequests";
        dgvRecentRequests.ReadOnly = true;
        dgvRecentRequests.RowHeadersVisible = false;
        dgvRecentRequests.RowTemplate.Height = 40;
        dgvRecentRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRecentRequests.TabIndex = 0;
        // 
        // colRequestID
        // 
        colRequestID.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRequestID.FillWeight = 80F;
        colRequestID.HeaderText = "Request ID";
        colRequestID.MinimumWidth = 75;
        colRequestID.Name = "colRequestID";
        colRequestID.ReadOnly = true;
        // 
        // colPatientName
        // 
        colPatientName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPatientName.FillWeight = 125F;
        colPatientName.HeaderText = "Patient Name";
        colPatientName.MinimumWidth = 105;
        colPatientName.Name = "colPatientName";
        colPatientName.ReadOnly = true;
        // 
        // colBloodType
        // 
        colBloodType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colBloodType.FillWeight = 80F;
        colBloodType.HeaderText = "Blood Type";
        colBloodType.MinimumWidth = 80;
        colBloodType.Name = "colBloodType";
        colBloodType.ReadOnly = true;
        // 
        // colUnits
        // 
        colUnits.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colUnits.FillWeight = 55F;
        colUnits.HeaderText = "Units";
        colUnits.MinimumWidth = 55;
        colUnits.Name = "colUnits";
        colUnits.ReadOnly = true;
        // 
        // colPriority
        // 
        colPriority.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPriority.FillWeight = 75F;
        colPriority.HeaderText = "Priority";
        colPriority.MinimumWidth = 70;
        colPriority.Name = "colPriority";
        colPriority.ReadOnly = true;
        // 
        // colStatus
        // 
        colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colStatus.FillWeight = 75F;
        colStatus.HeaderText = "Status";
        colStatus.MinimumWidth = 65;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        // 
        // colRequestDate
        // 
        colRequestDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRequestDate.FillWeight = 105F;
        colRequestDate.HeaderText = "Request Date";
        colRequestDate.MinimumWidth = 100;
        colRequestDate.Name = "colRequestDate";
        colRequestDate.ReadOnly = true;
        // 
        // tableDashboardLayout
        // 
        tableDashboardLayout.ColumnCount = 1;
        tableDashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableDashboardLayout.Controls.Add(panelHeader, 0, 0);
        tableDashboardLayout.Controls.Add(panelStatistics, 0, 1);
        tableDashboardLayout.Controls.Add(panelRecentRequestsHeader, 0, 2);
        tableDashboardLayout.Controls.Add(panelRequestsTable, 0, 3);
        tableDashboardLayout.Dock = DockStyle.Fill;
        tableDashboardLayout.Margin = new Padding(0);
        tableDashboardLayout.Name = "tableDashboardLayout";
        tableDashboardLayout.Padding = new Padding(0);
        tableDashboardLayout.RowCount = 4;
        tableDashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        tableDashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142F));
        tableDashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tableDashboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableDashboardLayout.TabIndex = 0;
        // 
        // DashboardControl
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(243, 245, 249);
        Controls.Add(tableDashboardLayout);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(640, 500);
        Name = "DashboardControl";
        Padding = new Padding(0);
        Size = new Size(1000, 690);
        panelHeader.ResumeLayout(false);
        panelStatistics.ResumeLayout(false);
        tableLayoutStatistics.ResumeLayout(false);
        cardTotalRequests.ResumeLayout(false);
        cardApproved.ResumeLayout(false);
        cardDeclined.ResumeLayout(false);
        cardPending.ResumeLayout(false);
        panelRecentRequestsHeader.ResumeLayout(false);
        panelRequestsTable.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvRecentRequests).EndInit();
        tableDashboardLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
