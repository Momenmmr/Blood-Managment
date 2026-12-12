namespace Blood_Managment
{
    partial class DonorsControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            lblDonorsTitle = new Label();
            lblSearch = new Label();
            txtSearchDonors = new TextBox();
            dgvDonors = new DataGridView();
            colDonorId = new DataGridViewTextBoxColumn();
            colDonorName = new DataGridViewTextBoxColumn();
            colDonorAge = new DataGridViewTextBoxColumn();
            colDonorBloodType = new DataGridViewTextBoxColumn();
            colDonorPhone = new DataGridViewTextBoxColumn();
            colLastDonation = new DataGridViewTextBoxColumn();
            btnAddDonation = new Button();
            btnRecordDonation = new Button();
            btnEditDonor = new Button();
            btnDeleteDonor = new Button();
            progressBarDonors = new ProgressBar();
            lblDonorRefreshStatus = new Label();
            btnCancelRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDonors).BeginInit();
            SuspendLayout();
            // 
            // lblDonorsTitle
            // 
            lblDonorsTitle.AutoSize = true;
            lblDonorsTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDonorsTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblDonorsTitle.Location = new Point(30, 30);
            lblDonorsTitle.Name = "lblDonorsTitle";
            lblDonorsTitle.Size = new Size(148, 50);
            lblDonorsTitle.TabIndex = 0;
            lblDonorsTitle.Text = "Donors";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.FromArgb(37, 37, 37);
            lblSearch.Location = new Point(30, 110);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(138, 23);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search donors...";
            // 
            // txtSearchDonors
            // 
            txtSearchDonors.BackColor = Color.White;
            txtSearchDonors.BorderStyle = BorderStyle.FixedSingle;
            txtSearchDonors.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchDonors.ForeColor = Color.FromArgb(51, 51, 51);
            txtSearchDonors.Location = new Point(30, 134);
            txtSearchDonors.Name = "txtSearchDonors";
            txtSearchDonors.PlaceholderText = "Search by name or donor ID...";
            txtSearchDonors.Size = new Size(360, 30);
            txtSearchDonors.TabIndex = 3;
            // 
            // dgvDonors
            // 
            dgvDonors.AllowUserToAddRows = false;
            dgvDonors.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(247, 245, 246);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(51, 51, 51);
            dgvDonors.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvDonors.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDonors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonors.BackgroundColor = Color.White;
            dgvDonors.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(240, 238, 240);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(37, 37, 37);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(240, 238, 240);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(37, 37, 37);
            dgvDonors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvDonors.ColumnHeadersHeight = 42;
            dgvDonors.Columns.AddRange(new DataGridViewColumn[] { colDonorId, colDonorName, colDonorAge, colDonorBloodType, colDonorPhone, colLastDonation });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(51, 51, 51);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(243, 218, 221);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(37, 37, 37);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvDonors.DefaultCellStyle = dataGridViewCellStyle9;
            dgvDonors.EnableHeadersVisualStyles = false;
            dgvDonors.GridColor = Color.FromArgb(229, 225, 226);
            dgvDonors.Location = new Point(30, 185);
            dgvDonors.MultiSelect = false;
            dgvDonors.Name = "dgvDonors";
            dgvDonors.ReadOnly = true;
            dgvDonors.RowHeadersVisible = false;
            dgvDonors.RowHeadersWidth = 51;
            dgvDonors.RowTemplate.Height = 38;
            dgvDonors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonors.Size = new Size(960, 350);
            dgvDonors.TabIndex = 4;
            dgvDonors.CellContentClick += dgvDonors_CellContentClick;
            dgvDonors.SelectionChanged += dgvDonors_SelectionChanged;
            // 
            // colDonorId
            // 
            colDonorId.HeaderText = "Donor ID";
            colDonorId.MinimumWidth = 6;
            colDonorId.Name = "colDonorId";
            colDonorId.ReadOnly = true;
            // 
            // colDonorName
            // 
            colDonorName.HeaderText = "Name";
            colDonorName.MinimumWidth = 6;
            colDonorName.Name = "colDonorName";
            colDonorName.ReadOnly = true;
            // 
            // colDonorAge
            // 
            colDonorAge.HeaderText = "Age";
            colDonorAge.MinimumWidth = 6;
            colDonorAge.Name = "colDonorAge";
            colDonorAge.ReadOnly = true;
            // 
            // colDonorBloodType
            // 
            colDonorBloodType.HeaderText = "Blood Type";
            colDonorBloodType.MinimumWidth = 6;
            colDonorBloodType.Name = "colDonorBloodType";
            colDonorBloodType.ReadOnly = true;
            // 
            // colDonorPhone
            // 
            colDonorPhone.HeaderText = "Phone";
            colDonorPhone.MinimumWidth = 6;
            colDonorPhone.Name = "colDonorPhone";
            colDonorPhone.ReadOnly = true;
            // 
            // colLastDonation
            // 
            colLastDonation.HeaderText = "Last Donation";
            colLastDonation.MinimumWidth = 6;
            colLastDonation.Name = "colLastDonation";
            colLastDonation.ReadOnly = true;
            // 
            // btnAddDonation
            // 
            btnAddDonation.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddDonation.BackColor = Color.FromArgb(165, 42, 50);
            btnAddDonation.Cursor = Cursors.Hand;
            btnAddDonation.FlatAppearance.BorderSize = 0;
            btnAddDonation.FlatAppearance.MouseOverBackColor = Color.FromArgb(116, 27, 37);
            btnAddDonation.FlatStyle = FlatStyle.Flat;
            btnAddDonation.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddDonation.ForeColor = Color.White;
            btnAddDonation.Location = new Point(670, 134);
            btnAddDonation.Name = "btnAddDonation";
            btnAddDonation.Size = new Size(160, 42);
            btnAddDonation.TabIndex = 5;
            btnAddDonation.Text = "+ Add Donor";
            btnAddDonation.UseVisualStyleBackColor = false;
            // 
            // btnRecordDonation
            // 
            btnRecordDonation.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRecordDonation.BackColor = Color.FromArgb(165, 42, 50);
            btnRecordDonation.Cursor = Cursors.Hand;
            btnRecordDonation.FlatAppearance.BorderSize = 0;
            btnRecordDonation.FlatAppearance.MouseOverBackColor = Color.FromArgb(116, 27, 37);
            btnRecordDonation.FlatStyle = FlatStyle.Flat;
            btnRecordDonation.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecordDonation.ForeColor = Color.White;
            btnRecordDonation.Location = new Point(840, 134);
            btnRecordDonation.Name = "btnRecordDonation";
            btnRecordDonation.Size = new Size(160, 42);
            btnRecordDonation.TabIndex = 6;
            btnRecordDonation.Text = "Record Donation";
            btnRecordDonation.UseVisualStyleBackColor = false;
            // 
            // btnEditDonor
            // 
            btnEditDonor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditDonor.BackColor = Color.FromArgb(165, 42, 50);
            btnEditDonor.Cursor = Cursors.Hand;
            btnEditDonor.Enabled = false;
            btnEditDonor.FlatAppearance.BorderSize = 0;
            btnEditDonor.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 65, 91);
            btnEditDonor.FlatStyle = FlatStyle.Flat;
            btnEditDonor.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditDonor.ForeColor = Color.White;
            btnEditDonor.Location = new Point(500, 134);
            btnEditDonor.Name = "btnEditDonor";
            btnEditDonor.Size = new Size(78, 42);
            btnEditDonor.TabIndex = 10;
            btnEditDonor.Text = "Edit";
            btnEditDonor.UseVisualStyleBackColor = false;
            btnEditDonor.Click += btnEditDonor_Click;
            // 
            // btnDeleteDonor
            // 
            btnDeleteDonor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteDonor.BackColor = Color.FromArgb(165, 42, 50);
            btnDeleteDonor.Cursor = Cursors.Hand;
            btnDeleteDonor.Enabled = false;
            btnDeleteDonor.FlatAppearance.BorderSize = 0;
            btnDeleteDonor.FlatAppearance.MouseOverBackColor = Color.FromArgb(116, 27, 37);
            btnDeleteDonor.FlatStyle = FlatStyle.Flat;
            btnDeleteDonor.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteDonor.ForeColor = Color.White;
            btnDeleteDonor.Location = new Point(585, 134);
            btnDeleteDonor.Name = "btnDeleteDonor";
            btnDeleteDonor.Size = new Size(78, 42);
            btnDeleteDonor.TabIndex = 11;
            btnDeleteDonor.Text = "Delete";
            btnDeleteDonor.UseVisualStyleBackColor = false;
            btnDeleteDonor.Click += btnDeleteDonor_Click;
            // 
            // progressBarDonors
            // 
            progressBarDonors.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            progressBarDonors.Location = new Point(30, 550);
            progressBarDonors.Name = "progressBarDonors";
            progressBarDonors.Size = new Size(620, 18);
            progressBarDonors.TabIndex = 7;
            progressBarDonors.Visible = false;
            // 
            // lblDonorRefreshStatus
            // 
            lblDonorRefreshStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDonorRefreshStatus.AutoEllipsis = true;
            lblDonorRefreshStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDonorRefreshStatus.ForeColor = Color.FromArgb(37, 37, 37);
            lblDonorRefreshStatus.Location = new Point(30, 572);
            lblDonorRefreshStatus.Name = "lblDonorRefreshStatus";
            lblDonorRefreshStatus.Size = new Size(780, 24);
            lblDonorRefreshStatus.TabIndex = 8;
            lblDonorRefreshStatus.Visible = false;
            // 
            // btnCancelRefresh
            // 
            btnCancelRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancelRefresh.BackColor = Color.FromArgb(165, 42, 50);
            btnCancelRefresh.Cursor = Cursors.Hand;
            btnCancelRefresh.FlatAppearance.BorderSize = 0;
            btnCancelRefresh.FlatStyle = FlatStyle.Flat;
            btnCancelRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelRefresh.ForeColor = Color.White;
            btnCancelRefresh.Location = new Point(840, 548);
            btnCancelRefresh.Name = "btnCancelRefresh";
            btnCancelRefresh.Size = new Size(160, 42);
            btnCancelRefresh.TabIndex = 9;
            btnCancelRefresh.Text = "Cancel Refresh";
            btnCancelRefresh.UseVisualStyleBackColor = false;
            btnCancelRefresh.Visible = false;
            // 
            // DonorsControl
            // 
            AccessibleName = "DonorsControl";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 244);
            Controls.Add(btnCancelRefresh);
            Controls.Add(lblDonorRefreshStatus);
            Controls.Add(progressBarDonors);
            Controls.Add(btnDeleteDonor);
            Controls.Add(btnEditDonor);
            Controls.Add(btnRecordDonation);
            Controls.Add(btnAddDonation);
            Controls.Add(dgvDonors);
            Controls.Add(txtSearchDonors);
            Controls.Add(lblSearch);
            Controls.Add(lblDonorsTitle);
            Name = "DonorsControl";
            Size = new Size(1020, 606);
            Load += DonorsControl_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDonors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDonorsTitle;
        private Label lblSearch;
        private TextBox txtSearchDonors;
        private DataGridView dgvDonors;
        private DataGridViewTextBoxColumn colDonorId;
        private DataGridViewTextBoxColumn colDonorName;
        private DataGridViewTextBoxColumn colDonorAge;
        private DataGridViewTextBoxColumn colDonorBloodType;
        private DataGridViewTextBoxColumn colDonorPhone;
        private DataGridViewTextBoxColumn colLastDonation;
        private Button btnAddDonation;
        private Button btnRecordDonation;
        private Button btnEditDonor;
        private Button btnDeleteDonor;
        private ProgressBar progressBarDonors;
        private Label lblDonorRefreshStatus;
        private Button btnCancelRefresh;
    }
}
