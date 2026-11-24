namespace Blood_Managment
{
    partial class RequestsControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingRowStyle = new DataGridViewCellStyle();
            lblRequestsTitle = new Label();
            lblRequestsSubtitle = new Label();
            pnlTotalRequests = new Panel();
            lblTotalRequestsValue = new Label();
            lblTotalRequestsTitle = new Label();
            pnlTotalRequestsAccent = new Panel();
            pnlPendingRequests = new Panel();
            lblPendingRequestsValue = new Label();
            lblPendingRequestsTitle = new Label();
            pnlPendingRequestsAccent = new Panel();
            pnlApprovedRequests = new Panel();
            lblApprovedRequestsValue = new Label();
            lblApprovedRequestsTitle = new Label();
            pnlApprovedRequestsAccent = new Panel();
            pnlUrgentRequests = new Panel();
            lblUrgentRequestsValue = new Label();
            lblUrgentRequestsTitle = new Label();
            pnlUrgentRequestsAccent = new Panel();
            lblRequestOverview = new Label();
            txtSearchRequests = new TextBox();
            cmbBloodType = new ComboBox();
            cmbStatus = new ComboBox();
            btnNewRequest = new Button();
            dgvRequests = new DataGridView();
            colRequestId = new DataGridViewTextBoxColumn();
            colPatientName = new DataGridViewTextBoxColumn();
            colHospital = new DataGridViewTextBoxColumn();
            colRequestBloodType = new DataGridViewTextBoxColumn();
            colUnitsRequired = new DataGridViewTextBoxColumn();
            colRequestDate = new DataGridViewTextBoxColumn();
            colPriority = new DataGridViewTextBoxColumn();
            colRequestStatus = new DataGridViewTextBoxColumn();
            pnlTotalRequests.SuspendLayout();
            pnlPendingRequests.SuspendLayout();
            pnlApprovedRequests.SuspendLayout();
            pnlUrgentRequests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // lblRequestsTitle
            // 
            lblRequestsTitle.AutoSize = true;
            lblRequestsTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRequestsTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblRequestsTitle.Location = new Point(30, 30);
            lblRequestsTitle.Name = "lblRequestsTitle";
            lblRequestsTitle.TabIndex = 0;
            lblRequestsTitle.Text = "Blood Requests";
            // 
            // lblRequestsSubtitle
            // 
            lblRequestsSubtitle.AutoSize = true;
            lblRequestsSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRequestsSubtitle.ForeColor = Color.FromArgb(119, 119, 119);
            lblRequestsSubtitle.Location = new Point(30, 72);
            lblRequestsSubtitle.Name = "lblRequestsSubtitle";
            lblRequestsSubtitle.TabIndex = 1;
            lblRequestsSubtitle.Text = "Manage and track blood requests";
            // 
            // pnlTotalRequests
            // 
            pnlTotalRequests.BackColor = Color.White;
            pnlTotalRequests.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalRequests.Controls.Add(lblTotalRequestsValue);
            pnlTotalRequests.Controls.Add(lblTotalRequestsTitle);
            pnlTotalRequests.Controls.Add(pnlTotalRequestsAccent);
            pnlTotalRequests.Location = new Point(30, 110);
            pnlTotalRequests.Name = "pnlTotalRequests";
            pnlTotalRequests.Size = new Size(215, 85);
            pnlTotalRequests.TabIndex = 2;
            // 
            // lblTotalRequestsValue
            // 
            lblTotalRequestsValue.AutoSize = true;
            lblTotalRequestsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRequestsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblTotalRequestsValue.Location = new Point(20, 30);
            lblTotalRequestsValue.Name = "lblTotalRequestsValue";
            lblTotalRequestsValue.TabIndex = 1;
            lblTotalRequestsValue.Text = "0";
            // 
            // lblTotalRequestsTitle
            // 
            lblTotalRequestsTitle.AutoSize = true;
            lblTotalRequestsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalRequestsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblTotalRequestsTitle.Location = new Point(24, 10);
            lblTotalRequestsTitle.Name = "lblTotalRequestsTitle";
            lblTotalRequestsTitle.TabIndex = 0;
            lblTotalRequestsTitle.Text = "Total Requests";
            // 
            // pnlTotalRequestsAccent
            // 
            pnlTotalRequestsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlTotalRequestsAccent.Dock = DockStyle.Left;
            pnlTotalRequestsAccent.Size = new Size(5, 83);
            pnlTotalRequestsAccent.TabIndex = 2;
            // 
            // pnlPendingRequests
            // 
            pnlPendingRequests.BackColor = Color.White;
            pnlPendingRequests.BorderStyle = BorderStyle.FixedSingle;
            pnlPendingRequests.Controls.Add(lblPendingRequestsValue);
            pnlPendingRequests.Controls.Add(lblPendingRequestsTitle);
            pnlPendingRequests.Controls.Add(pnlPendingRequestsAccent);
            pnlPendingRequests.Location = new Point(260, 110);
            pnlPendingRequests.Name = "pnlPendingRequests";
            pnlPendingRequests.Size = new Size(215, 85);
            pnlPendingRequests.TabIndex = 3;
            // 
            // lblPendingRequestsValue
            // 
            lblPendingRequestsValue.AutoSize = true;
            lblPendingRequestsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingRequestsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblPendingRequestsValue.Location = new Point(20, 30);
            lblPendingRequestsValue.Name = "lblPendingRequestsValue";
            lblPendingRequestsValue.TabIndex = 1;
            lblPendingRequestsValue.Text = "0";
            // 
            // lblPendingRequestsTitle
            // 
            lblPendingRequestsTitle.AutoSize = true;
            lblPendingRequestsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendingRequestsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblPendingRequestsTitle.Location = new Point(24, 10);
            lblPendingRequestsTitle.Name = "lblPendingRequestsTitle";
            lblPendingRequestsTitle.TabIndex = 0;
            lblPendingRequestsTitle.Text = "Pending Requests";
            // 
            // pnlPendingRequestsAccent
            // 
            pnlPendingRequestsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlPendingRequestsAccent.Dock = DockStyle.Left;
            pnlPendingRequestsAccent.Size = new Size(5, 83);
            pnlPendingRequestsAccent.TabIndex = 2;
            // 
            // pnlApprovedRequests
            // 
            pnlApprovedRequests.BackColor = Color.White;
            pnlApprovedRequests.BorderStyle = BorderStyle.FixedSingle;
            pnlApprovedRequests.Controls.Add(lblApprovedRequestsValue);
            pnlApprovedRequests.Controls.Add(lblApprovedRequestsTitle);
            pnlApprovedRequests.Controls.Add(pnlApprovedRequestsAccent);
            pnlApprovedRequests.Location = new Point(490, 110);
            pnlApprovedRequests.Name = "pnlApprovedRequests";
            pnlApprovedRequests.Size = new Size(215, 85);
            pnlApprovedRequests.TabIndex = 4;
            // 
            // lblApprovedRequestsValue
            // 
            lblApprovedRequestsValue.AutoSize = true;
            lblApprovedRequestsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApprovedRequestsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblApprovedRequestsValue.Location = new Point(20, 30);
            lblApprovedRequestsValue.Name = "lblApprovedRequestsValue";
            lblApprovedRequestsValue.TabIndex = 1;
            lblApprovedRequestsValue.Text = "0";
            // 
            // lblApprovedRequestsTitle
            // 
            lblApprovedRequestsTitle.AutoSize = true;
            lblApprovedRequestsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApprovedRequestsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblApprovedRequestsTitle.Location = new Point(24, 10);
            lblApprovedRequestsTitle.Name = "lblApprovedRequestsTitle";
            lblApprovedRequestsTitle.TabIndex = 0;
            lblApprovedRequestsTitle.Text = "Approved Requests";
            // 
            // pnlApprovedRequestsAccent
            // 
            pnlApprovedRequestsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlApprovedRequestsAccent.Dock = DockStyle.Left;
            pnlApprovedRequestsAccent.Size = new Size(5, 83);
            pnlApprovedRequestsAccent.TabIndex = 2;
            // 
            // pnlUrgentRequests
            // 
            pnlUrgentRequests.BackColor = Color.White;
            pnlUrgentRequests.BorderStyle = BorderStyle.FixedSingle;
            pnlUrgentRequests.Controls.Add(lblUrgentRequestsValue);
            pnlUrgentRequests.Controls.Add(lblUrgentRequestsTitle);
            pnlUrgentRequests.Controls.Add(pnlUrgentRequestsAccent);
            pnlUrgentRequests.Location = new Point(720, 110);
            pnlUrgentRequests.Name = "pnlUrgentRequests";
            pnlUrgentRequests.Size = new Size(215, 85);
            pnlUrgentRequests.TabIndex = 5;
            // 
            // lblUrgentRequestsValue
            // 
            lblUrgentRequestsValue.AutoSize = true;
            lblUrgentRequestsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUrgentRequestsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblUrgentRequestsValue.Location = new Point(20, 30);
            lblUrgentRequestsValue.Name = "lblUrgentRequestsValue";
            lblUrgentRequestsValue.TabIndex = 1;
            lblUrgentRequestsValue.Text = "0";
            // 
            // lblUrgentRequestsTitle
            // 
            lblUrgentRequestsTitle.AutoSize = true;
            lblUrgentRequestsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUrgentRequestsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblUrgentRequestsTitle.Location = new Point(24, 10);
            lblUrgentRequestsTitle.Name = "lblUrgentRequestsTitle";
            lblUrgentRequestsTitle.TabIndex = 0;
            lblUrgentRequestsTitle.Text = "Urgent Requests";
            // 
            // pnlUrgentRequestsAccent
            // 
            pnlUrgentRequestsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlUrgentRequestsAccent.Dock = DockStyle.Left;
            pnlUrgentRequestsAccent.Size = new Size(5, 83);
            pnlUrgentRequestsAccent.TabIndex = 2;
            // 
            // lblRequestOverview
            // 
            lblRequestOverview.AutoSize = true;
            lblRequestOverview.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRequestOverview.ForeColor = Color.FromArgb(37, 37, 37);
            lblRequestOverview.Location = new Point(30, 220);
            lblRequestOverview.Name = "lblRequestOverview";
            lblRequestOverview.TabIndex = 6;
            lblRequestOverview.Text = "Blood Request Overview";
            // 
            // txtSearchRequests
            // 
            txtSearchRequests.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtSearchRequests.BackColor = Color.White;
            txtSearchRequests.BorderStyle = BorderStyle.FixedSingle;
            txtSearchRequests.Font = new Font("Segoe UI", 10F);
            txtSearchRequests.Location = new Point(30, 255);
            txtSearchRequests.Name = "txtSearchRequests";
            txtSearchRequests.PlaceholderText = "Search requests...";
            txtSearchRequests.Size = new Size(250, 30);
            txtSearchRequests.TabIndex = 7;
            // 
            // cmbBloodType
            // 
            cmbBloodType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBloodType.Font = new Font("Segoe UI", 10F);
            cmbBloodType.Items.AddRange(new object[] { "All", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            cmbBloodType.Location = new Point(295, 255);
            cmbBloodType.Name = "cmbBloodType";
            cmbBloodType.Size = new Size(125, 31);
            cmbBloodType.SelectedIndex = 0;
            cmbBloodType.TabIndex = 8;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10F);
            cmbStatus.Items.AddRange(new object[] { "All", "Pending", "Approved", "Fulfilled", "Rejected" });
            cmbStatus.Location = new Point(435, 255);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(145, 31);
            cmbStatus.SelectedIndex = 0;
            cmbStatus.TabIndex = 9;
            // 
            // btnNewRequest
            // 
            btnNewRequest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewRequest.BackColor = Color.FromArgb(165, 42, 50);
            btnNewRequest.Cursor = Cursors.Hand;
            btnNewRequest.FlatAppearance.BorderSize = 0;
            btnNewRequest.FlatAppearance.MouseOverBackColor = Color.FromArgb(116, 27, 37);
            btnNewRequest.FlatStyle = FlatStyle.Flat;
            btnNewRequest.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewRequest.ForeColor = Color.White;
            btnNewRequest.Location = new Point(830, 255);
            btnNewRequest.Name = "btnNewRequest";
            btnNewRequest.Size = new Size(160, 42);
            btnNewRequest.TabIndex = 10;
            btnNewRequest.Text = "+ New Request";
            btnNewRequest.UseVisualStyleBackColor = false;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.White;
            dgvRequests.BorderStyle = BorderStyle.None;
            dgvRequests.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvRequests.ColumnHeadersHeight = 42;
            dgvRequests.Columns.AddRange(new DataGridViewColumn[] { colRequestId, colPatientName, colHospital, colRequestBloodType, colUnitsRequired, colRequestDate, colPriority, colRequestStatus });
            dgvRequests.DefaultCellStyle = rowStyle;
            dgvRequests.EnableHeadersVisualStyles = false;
            dgvRequests.GridColor = Color.FromArgb(229, 225, 226);
            dgvRequests.Location = new Point(30, 305);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.RowTemplate.Height = 34;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(960, 265);
            dgvRequests.TabIndex = 11;
            dgvRequests.AlternatingRowsDefaultCellStyle = alternatingRowStyle;
            // 
            // colRequestId
            // 
            colRequestId.HeaderText = "Request ID";
            colRequestId.Name = "colRequestId";
            colRequestId.ReadOnly = true;
            // 
            // colPatientName
            // 
            colPatientName.HeaderText = "Patient Name";
            colPatientName.Name = "colPatientName";
            colPatientName.ReadOnly = true;
            // 
            // colHospital
            // 
            colHospital.HeaderText = "Hospital";
            colHospital.Name = "colHospital";
            colHospital.ReadOnly = true;
            // 
            // colRequestBloodType
            // 
            colRequestBloodType.HeaderText = "Blood Type";
            colRequestBloodType.Name = "colRequestBloodType";
            colRequestBloodType.ReadOnly = true;
            // 
            // colUnitsRequired
            // 
            colUnitsRequired.HeaderText = "Units Required";
            colUnitsRequired.Name = "colUnitsRequired";
            colUnitsRequired.ReadOnly = true;
            // 
            // colRequestDate
            // 
            colRequestDate.HeaderText = "Request Date";
            colRequestDate.Name = "colRequestDate";
            colRequestDate.ReadOnly = true;
            // 
            // colPriority
            // 
            colPriority.HeaderText = "Priority";
            colPriority.Name = "colPriority";
            colPriority.ReadOnly = true;
            // 
            // colRequestStatus
            // 
            colRequestStatus.HeaderText = "Status";
            colRequestStatus.Name = "colRequestStatus";
            colRequestStatus.ReadOnly = true;
            // 
            // headerStyle
            // 
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(240, 238, 240);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyle.ForeColor = Color.FromArgb(37, 37, 37);
            headerStyle.SelectionBackColor = Color.FromArgb(240, 238, 240);
            headerStyle.SelectionForeColor = Color.FromArgb(37, 37, 37);
            // 
            // rowStyle
            // 
            rowStyle.BackColor = Color.White;
            rowStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rowStyle.ForeColor = Color.FromArgb(51, 51, 51);
            rowStyle.SelectionBackColor = Color.FromArgb(243, 218, 221);
            rowStyle.SelectionForeColor = Color.FromArgb(37, 37, 37);
            // 
            // alternatingRowStyle
            // 
            alternatingRowStyle.BackColor = Color.FromArgb(247, 245, 246);
            alternatingRowStyle.ForeColor = Color.FromArgb(51, 51, 51);
            // 
            // RequestsControl
            // 
            AccessibleName = "RequestsControl";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 244);
            Controls.Add(dgvRequests);
            Controls.Add(btnNewRequest);
            Controls.Add(cmbStatus);
            Controls.Add(cmbBloodType);
            Controls.Add(txtSearchRequests);
            Controls.Add(lblRequestOverview);
            Controls.Add(pnlUrgentRequests);
            Controls.Add(pnlApprovedRequests);
            Controls.Add(pnlPendingRequests);
            Controls.Add(pnlTotalRequests);
            Controls.Add(lblRequestsSubtitle);
            Controls.Add(lblRequestsTitle);
            Name = "RequestsControl";
            Size = new Size(1020, 606);
            pnlTotalRequests.ResumeLayout(false);
            pnlTotalRequests.PerformLayout();
            pnlPendingRequests.ResumeLayout(false);
            pnlPendingRequests.PerformLayout();
            pnlApprovedRequests.ResumeLayout(false);
            pnlApprovedRequests.PerformLayout();
            pnlUrgentRequests.ResumeLayout(false);
            pnlUrgentRequests.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRequestsTitle;
        private Label lblRequestsSubtitle;
        private Panel pnlTotalRequests;
        private Label lblTotalRequestsValue;
        private Label lblTotalRequestsTitle;
        private Panel pnlTotalRequestsAccent;
        private Panel pnlPendingRequests;
        private Label lblPendingRequestsValue;
        private Label lblPendingRequestsTitle;
        private Panel pnlPendingRequestsAccent;
        private Panel pnlApprovedRequests;
        private Label lblApprovedRequestsValue;
        private Label lblApprovedRequestsTitle;
        private Panel pnlApprovedRequestsAccent;
        private Panel pnlUrgentRequests;
        private Label lblUrgentRequestsValue;
        private Label lblUrgentRequestsTitle;
        private Panel pnlUrgentRequestsAccent;
        private Label lblRequestOverview;
        private TextBox txtSearchRequests;
        private ComboBox cmbBloodType;
        private ComboBox cmbStatus;
        private Button btnNewRequest;
        private DataGridView dgvRequests;
        private DataGridViewTextBoxColumn colRequestId;
        private DataGridViewTextBoxColumn colPatientName;
        private DataGridViewTextBoxColumn colHospital;
        private DataGridViewTextBoxColumn colRequestBloodType;
        private DataGridViewTextBoxColumn colUnitsRequired;
        private DataGridViewTextBoxColumn colRequestDate;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colRequestStatus;
    }
}
