namespace hospital_client
{
    partial class dashboardPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlConnection = new Panel();
            lblConnectionAddress = new Label();
            lblConnectionStatus = new Label();
            lblConnectionTitle = new Label();
            btnConnect = new Button();
            pnlTotalRequests = new Panel();
            lblTotalRequests = new Label();
            lblTotalRequestsTitle = new Label();
            tlpStatistics = new TableLayoutPanel();
            pnlApproved = new Panel();
            lblApproved = new Label();
            lblApprovedTitle = new Label();
            pnlRecentRequests = new Panel();
            lblWaiting = new Label();
            lblRecentDescription = new Label();
            lblRecentTitle = new Label();
            btnCreateRequest = new Button();
            pnlConnection.SuspendLayout();
            pnlTotalRequests.SuspendLayout();
            pnlApproved.SuspendLayout();
            pnlRecentRequests.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(23, 44, 69);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(180, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dashboard";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblSubtitle.Location = new Point(26, 72);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(215, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Welcome to the Hospital Portal";
            // 
            // pnlConnection
            // 
            pnlConnection.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlConnection.BackColor = Color.White;
            pnlConnection.Controls.Add(btnConnect);
            pnlConnection.Controls.Add(lblConnectionAddress);
            pnlConnection.Controls.Add(lblConnectionStatus);
            pnlConnection.Controls.Add(lblConnectionTitle);
            pnlConnection.Location = new Point(26, 112);
            pnlConnection.Name = "pnlConnection";
            pnlConnection.Size = new Size(850, 84);
            pnlConnection.TabIndex = 2;
            // 
            // lblConnectionAddress
            // 
            lblConnectionAddress.AutoSize = true;
            lblConnectionAddress.Font = new Font("Segoe UI", 10F);
            lblConnectionAddress.ForeColor = Color.FromArgb(23, 44, 69);
            lblConnectionAddress.Location = new Point(112, 45);
            lblConnectionAddress.Name = "lblConnectionAddress";
            lblConnectionAddress.Size = new Size(105, 23);
            lblConnectionAddress.TabIndex = 2;
            lblConnectionAddress.Text = "";
            lblConnectionAddress.Visible = false;
            // 
            // lblConnectionStatus
            // 
            lblConnectionStatus.AutoSize = true;
            lblConnectionStatus.BackColor = Color.FromArgb(218, 245, 229);
            lblConnectionStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConnectionStatus.ForeColor = Color.FromArgb(0, 139, 62);
            lblConnectionStatus.Location = new Point(14, 45);
            lblConnectionStatus.Name = "lblConnectionStatus";
            lblConnectionStatus.Padding = new Padding(8, 3, 8, 3);
            lblConnectionStatus.Size = new Size(82, 27);
            lblConnectionStatus.TabIndex = 1;
            lblConnectionStatus.Text = "Disconnected";
            lblConnectionStatus.Visible = true;
            // 
            // lblConnectionTitle
            // 
            lblConnectionTitle.AutoSize = true;
            lblConnectionTitle.Font = new Font("Segoe UI", 10F);
            lblConnectionTitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblConnectionTitle.Location = new Point(14, 12);
            lblConnectionTitle.Name = "lblConnectionTitle";
            lblConnectionTitle.Size = new Size(131, 23);
            lblConnectionTitle.TabIndex = 0;
            lblConnectionTitle.Text = "Server Connection";
            // 
            // btnConnect
            // 
            btnConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConnect.BackColor = Color.FromArgb(190, 30, 30);
            btnConnect.Cursor = Cursors.Hand;
            btnConnect.FlatAppearance.BorderSize = 0;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConnect.ForeColor = Color.White;
            btnConnect.Location = new Point(720, 36);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(116, 36);
            btnConnect.TabIndex = 3;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // pnlTotalRequests
            // 
            pnlTotalRequests.BackColor = Color.White;
            pnlTotalRequests.Controls.Add(lblTotalRequests);
            pnlTotalRequests.Controls.Add(lblTotalRequestsTitle);
            pnlTotalRequests.Dock = DockStyle.Fill;
            pnlTotalRequests.Margin = new Padding(0, 0, 8, 0);
            pnlTotalRequests.Name = "pnlTotalRequests";
            pnlTotalRequests.TabIndex = 3;
            // 
            // lblTotalRequests
            // 
            lblTotalRequests.AutoSize = true;
            lblTotalRequests.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblTotalRequests.ForeColor = Color.FromArgb(23, 44, 69);
            lblTotalRequests.Location = new Point(12, 38);
            lblTotalRequests.Name = "lblTotalRequests";
            lblTotalRequests.Size = new Size(48, 57);
            lblTotalRequests.TabIndex = 1;
            lblTotalRequests.Text = "0";
            // 
            // lblTotalRequestsTitle
            // 
            lblTotalRequestsTitle.AutoSize = true;
            lblTotalRequestsTitle.Font = new Font("Segoe UI", 10F);
            lblTotalRequestsTitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblTotalRequestsTitle.Location = new Point(12, 98);
            lblTotalRequestsTitle.Name = "lblTotalRequestsTitle";
            lblTotalRequestsTitle.Size = new Size(106, 23);
            lblTotalRequestsTitle.TabIndex = 0;
            lblTotalRequestsTitle.Text = "Total Requests";
            // 
            // pnlApproved
            // 
            pnlApproved.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlApproved.BackColor = Color.White;
            pnlApproved.Controls.Add(lblApproved);
            pnlApproved.Controls.Add(lblApprovedTitle);
            pnlApproved.Dock = DockStyle.Fill;
            pnlApproved.Margin = new Padding(8, 0, 0, 0);
            pnlApproved.Name = "pnlApproved";
            pnlApproved.TabIndex = 4;
            // 
            // lblApproved
            // 
            lblApproved.AutoSize = true;
            lblApproved.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblApproved.ForeColor = Color.FromArgb(23, 44, 69);
            lblApproved.Location = new Point(12, 38);
            lblApproved.Name = "lblApproved";
            lblApproved.Size = new Size(48, 57);
            lblApproved.TabIndex = 1;
            lblApproved.Text = "0";
            // 
            // lblApprovedTitle
            // 
            lblApprovedTitle.AutoSize = true;
            lblApprovedTitle.Font = new Font("Segoe UI", 10F);
            lblApprovedTitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblApprovedTitle.Location = new Point(12, 98);
            lblApprovedTitle.Name = "lblApprovedTitle";
            lblApprovedTitle.Size = new Size(75, 23);
            lblApprovedTitle.TabIndex = 0;
            lblApprovedTitle.Text = "Approved";
            //
            // tlpStatistics
            //
            tlpStatistics.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpStatistics.ColumnCount = 2;
            tlpStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStatistics.Controls.Add(pnlTotalRequests, 0, 0);
            tlpStatistics.Controls.Add(pnlApproved, 1, 0);
            tlpStatistics.Location = new Point(26, 210);
            tlpStatistics.Name = "tlpStatistics";
            tlpStatistics.RowCount = 1;
            tlpStatistics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStatistics.Size = new Size(850, 130);
            tlpStatistics.TabIndex = 7;
            //
            // pnlRecentRequests
            //
            pnlRecentRequests.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlRecentRequests.BackColor = Color.White;
            pnlRecentRequests.Controls.Add(lblWaiting);
            pnlRecentRequests.Controls.Add(lblRecentDescription);
            pnlRecentRequests.Controls.Add(lblRecentTitle);
            pnlRecentRequests.Location = new Point(26, 354);
            pnlRecentRequests.Name = "pnlRecentRequests";
            pnlRecentRequests.Size = new Size(850, 130);
            pnlRecentRequests.TabIndex = 5;
            // 
            // lblWaiting
            // 
            lblWaiting.AutoSize = true;
            lblWaiting.BackColor = Color.FromArgb(242, 242, 242);
            lblWaiting.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWaiting.ForeColor = Color.FromArgb(37, 37, 37);
            lblWaiting.Location = new Point(14, 92);
            lblWaiting.Name = "lblWaiting";
            lblWaiting.Padding = new Padding(8, 3, 8, 3);
            lblWaiting.Size = new Size(113, 26);
            lblWaiting.TabIndex = 2;
            lblWaiting.Text = "";
            lblWaiting.Visible = false;
            // 
            // lblRecentDescription
            // 
            lblRecentDescription.AutoSize = true;
            lblRecentDescription.Font = new Font("Segoe UI", 10F);
            lblRecentDescription.ForeColor = Color.FromArgb(103, 120, 145);
            lblRecentDescription.Location = new Point(14, 54);
            lblRecentDescription.Name = "lblRecentDescription";
            lblRecentDescription.Size = new Size(328, 23);
            lblRecentDescription.TabIndex = 1;
            lblRecentDescription.Text = "No recent requests.";
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblRecentTitle.Location = new Point(14, 14);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(158, 28);
            lblRecentTitle.TabIndex = 0;
            lblRecentTitle.Text = "Recent Requests";
            // 
            // btnCreateRequest
            // 
            btnCreateRequest.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCreateRequest.BackColor = Color.FromArgb(190, 30, 30);
            btnCreateRequest.Cursor = Cursors.Hand;
            btnCreateRequest.FlatAppearance.BorderSize = 0;
            btnCreateRequest.FlatStyle = FlatStyle.Flat;
            btnCreateRequest.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCreateRequest.ForeColor = Color.White;
            btnCreateRequest.Location = new Point(26, 504);
            btnCreateRequest.Name = "btnCreateRequest";
            btnCreateRequest.Size = new Size(850, 58);
            btnCreateRequest.TabIndex = 6;
            btnCreateRequest.Text = "+  Create Blood Request";
            btnCreateRequest.UseVisualStyleBackColor = false;
            btnCreateRequest.Click += btnCreateRequest_Click;
            // 
            // dashboardPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            Controls.Add(btnCreateRequest);
            Controls.Add(pnlRecentRequests);
            Controls.Add(tlpStatistics);
            Controls.Add(pnlConnection);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "dashboardPage";
            Padding = new Padding(0, 0, 16, 16);
            Size = new Size(902, 620);
            pnlConnection.ResumeLayout(false);
            pnlConnection.PerformLayout();
            pnlTotalRequests.ResumeLayout(false);
            pnlTotalRequests.PerformLayout();
            pnlApproved.ResumeLayout(false);
            pnlApproved.PerformLayout();
            pnlRecentRequests.ResumeLayout(false);
            pnlRecentRequests.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlConnection;
        private Label lblConnectionAddress;
        private Label lblConnectionStatus;
        private Label lblConnectionTitle;
        private Button btnConnect;
        private Panel pnlTotalRequests;
        private Label lblTotalRequests;
        private Label lblTotalRequestsTitle;
        private TableLayoutPanel tlpStatistics;
        private Panel pnlApproved;
        private Label lblApproved;
        private Label lblApprovedTitle;
        private Panel pnlRecentRequests;
        private Label lblWaiting;
        private Label lblRecentDescription;
        private Label lblRecentTitle;
        private Button btnCreateRequest;
    }
}
