namespace Blood_Managment
{
    partial class DashboardControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dgvPriorityRequests = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            colBloodType = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblPriorityRequests = new Label();
            pnlLowStock = new Panel();
            lblLowStock = new Label();
            lblLowStockTitle = new Label();
            pnlLowStockAccent = new Panel();
            pnlRequests = new Panel();
            lblRequests = new Label();
            lblRequestsTitle = new Label();
            pnlRequestsAccent = new Panel();
            pnlTotalUnits = new Panel();
            lblTotalUnits = new Label();
            lblTotalUnitsTitle = new Label();
            pnlTotalUnitsAccent = new Panel();
            pnlTotalDonors = new Panel();
            lblTotalDonors = new Label();
            lblTotalDonorsTitle = new Label();
            pnlTotalDonorsAccent = new Panel();
            lblPageSubtitle = new Label();
            lblPageTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPriorityRequests).BeginInit();
            pnlLowStock.SuspendLayout();
            pnlRequests.SuspendLayout();
            pnlTotalUnits.SuspendLayout();
            pnlTotalDonors.SuspendLayout();
            SuspendLayout();
            // 
            // dgvPriorityRequests
            // 
            dgvPriorityRequests.AllowUserToAddRows = false;
            dgvPriorityRequests.AllowUserToDeleteRows = false;
            dgvPriorityRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPriorityRequests.BackgroundColor = Color.White;
            dgvPriorityRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPriorityRequests.ColumnHeadersHeight = 29;
            dgvPriorityRequests.Columns.AddRange(new DataGridViewColumn[] { colName, colAge, colBloodType, colAmount, colStatus });
            dgvPriorityRequests.Location = new Point(112, 408);
            dgvPriorityRequests.Name = "dgvPriorityRequests";
            dgvPriorityRequests.ReadOnly = true;
            dgvPriorityRequests.RowHeadersVisible = false;
            dgvPriorityRequests.RowHeadersWidth = 51;
            dgvPriorityRequests.Size = new Size(850, 280);
            dgvPriorityRequests.TabIndex = 22;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colAge
            // 
            colAge.HeaderText = "Age";
            colAge.MinimumWidth = 6;
            colAge.Name = "colAge";
            colAge.ReadOnly = true;
            // 
            // colBloodType
            // 
            colBloodType.HeaderText = "Blood Type";
            colBloodType.MinimumWidth = 6;
            colBloodType.Name = "colBloodType";
            colBloodType.ReadOnly = true;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "Amount";
            colAmount.MinimumWidth = 6;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblPriorityRequests
            // 
            lblPriorityRequests.AutoSize = true;
            lblPriorityRequests.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriorityRequests.ForeColor = Color.FromArgb(37, 37, 37);
            lblPriorityRequests.Location = new Point(112, 373);
            lblPriorityRequests.Name = "lblPriorityRequests";
            lblPriorityRequests.Size = new Size(190, 30);
            lblPriorityRequests.TabIndex = 21;
            lblPriorityRequests.Text = "Priority Requests";
            // 
            // pnlLowStock
            // 
            pnlLowStock.BackColor = Color.White;
            pnlLowStock.BorderStyle = BorderStyle.FixedSingle;
            pnlLowStock.Controls.Add(lblLowStock);
            pnlLowStock.Controls.Add(lblLowStockTitle);
            pnlLowStock.Controls.Add(pnlLowStockAccent);
            pnlLowStock.Location = new Point(472, 218);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(330, 85);
            pnlLowStock.TabIndex = 20;
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.BackColor = Color.Transparent;
            lblLowStock.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowStock.ForeColor = Color.FromArgb(37, 37, 37);
            lblLowStock.Location = new Point(20, 30);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(46, 54);
            lblLowStock.TabIndex = 1;
            lblLowStock.Text = "0";
            // 
            // lblLowStockTitle
            // 
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.BackColor = Color.Transparent;
            lblLowStockTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLowStockTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblLowStockTitle.Location = new Point(24, 10);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Size = new Size(140, 25);
            lblLowStockTitle.TabIndex = 0;
            lblLowStockTitle.Text = "Low Stock Alert";
            // 
            // pnlLowStockAccent
            // 
            pnlLowStockAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlLowStockAccent.Location = new Point(0, 0);
            pnlLowStockAccent.Name = "pnlLowStockAccent";
            pnlLowStockAccent.Size = new Size(5, 83);
            pnlLowStockAccent.TabIndex = 2;
            // 
            // pnlRequests
            // 
            pnlRequests.BackColor = Color.White;
            pnlRequests.BorderStyle = BorderStyle.FixedSingle;
            pnlRequests.Controls.Add(lblRequests);
            pnlRequests.Controls.Add(lblRequestsTitle);
            pnlRequests.Controls.Add(pnlRequestsAccent);
            pnlRequests.Location = new Point(112, 218);
            pnlRequests.Name = "pnlRequests";
            pnlRequests.Size = new Size(330, 85);
            pnlRequests.TabIndex = 19;
            // 
            // lblRequests
            // 
            lblRequests.AutoSize = true;
            lblRequests.BackColor = Color.Transparent;
            lblRequests.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRequests.ForeColor = Color.FromArgb(37, 37, 37);
            lblRequests.Location = new Point(20, 30);
            lblRequests.Name = "lblRequests";
            lblRequests.Size = new Size(46, 54);
            lblRequests.TabIndex = 1;
            lblRequests.Text = "0";
            // 
            // lblRequestsTitle
            // 
            lblRequestsTitle.AutoSize = true;
            lblRequestsTitle.BackColor = Color.Transparent;
            lblRequestsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRequestsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblRequestsTitle.Location = new Point(24, 10);
            lblRequestsTitle.Name = "lblRequestsTitle";
            lblRequestsTitle.Size = new Size(86, 25);
            lblRequestsTitle.TabIndex = 0;
            lblRequestsTitle.Text = "Requests";
            // 
            // pnlRequestsAccent
            // 
            pnlRequestsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlRequestsAccent.Location = new Point(0, 0);
            pnlRequestsAccent.Name = "pnlRequestsAccent";
            pnlRequestsAccent.Size = new Size(5, 83);
            pnlRequestsAccent.TabIndex = 2;
            // 
            // pnlTotalUnits
            // 
            pnlTotalUnits.BackColor = Color.White;
            pnlTotalUnits.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalUnits.Controls.Add(lblTotalUnits);
            pnlTotalUnits.Controls.Add(lblTotalUnitsTitle);
            pnlTotalUnits.Controls.Add(pnlTotalUnitsAccent);
            pnlTotalUnits.Location = new Point(472, 113);
            pnlTotalUnits.Name = "pnlTotalUnits";
            pnlTotalUnits.Size = new Size(330, 85);
            pnlTotalUnits.TabIndex = 18;
            // 
            // lblTotalUnits
            // 
            lblTotalUnits.AutoSize = true;
            lblTotalUnits.BackColor = Color.Transparent;
            lblTotalUnits.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalUnits.ForeColor = Color.FromArgb(37, 37, 37);
            lblTotalUnits.Location = new Point(20, 30);
            lblTotalUnits.Name = "lblTotalUnits";
            lblTotalUnits.Size = new Size(46, 54);
            lblTotalUnits.TabIndex = 1;
            lblTotalUnits.Text = "0";
            // 
            // lblTotalUnitsTitle
            // 
            lblTotalUnitsTitle.AutoSize = true;
            lblTotalUnitsTitle.BackColor = Color.Transparent;
            lblTotalUnitsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalUnitsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblTotalUnitsTitle.Location = new Point(24, 10);
            lblTotalUnitsTitle.Name = "lblTotalUnitsTitle";
            lblTotalUnitsTitle.Size = new Size(100, 25);
            lblTotalUnitsTitle.TabIndex = 0;
            lblTotalUnitsTitle.Text = "Total Units";
            // 
            // pnlTotalUnitsAccent
            // 
            pnlTotalUnitsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlTotalUnitsAccent.Location = new Point(0, 0);
            pnlTotalUnitsAccent.Name = "pnlTotalUnitsAccent";
            pnlTotalUnitsAccent.Size = new Size(5, 83);
            pnlTotalUnitsAccent.TabIndex = 2;
            // 
            // pnlTotalDonors
            // 
            pnlTotalDonors.BackColor = Color.White;
            pnlTotalDonors.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalDonors.Controls.Add(lblTotalDonors);
            pnlTotalDonors.Controls.Add(lblTotalDonorsTitle);
            pnlTotalDonors.Controls.Add(pnlTotalDonorsAccent);
            pnlTotalDonors.Location = new Point(112, 113);
            pnlTotalDonors.Name = "pnlTotalDonors";
            pnlTotalDonors.Size = new Size(330, 85);
            pnlTotalDonors.TabIndex = 17;
            // 
            // lblTotalDonors
            // 
            lblTotalDonors.AutoSize = true;
            lblTotalDonors.BackColor = Color.Transparent;
            lblTotalDonors.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDonors.ForeColor = Color.FromArgb(37, 37, 37);
            lblTotalDonors.Location = new Point(20, 30);
            lblTotalDonors.Name = "lblTotalDonors";
            lblTotalDonors.Size = new Size(46, 54);
            lblTotalDonors.TabIndex = 1;
            lblTotalDonors.Text = "0";
            // 
            // lblTotalDonorsTitle
            // 
            lblTotalDonorsTitle.AutoSize = true;
            lblTotalDonorsTitle.BackColor = Color.Transparent;
            lblTotalDonorsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalDonorsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblTotalDonorsTitle.Location = new Point(24, 10);
            lblTotalDonorsTitle.Name = "lblTotalDonorsTitle";
            lblTotalDonorsTitle.Size = new Size(118, 25);
            lblTotalDonorsTitle.TabIndex = 0;
            lblTotalDonorsTitle.Text = "Total Donors";
            // 
            // pnlTotalDonorsAccent
            // 
            pnlTotalDonorsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlTotalDonorsAccent.Location = new Point(0, 0);
            pnlTotalDonorsAccent.Name = "pnlTotalDonorsAccent";
            pnlTotalDonorsAccent.Size = new Size(5, 83);
            pnlTotalDonorsAccent.TabIndex = 2;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.BackColor = Color.Transparent;
            lblPageSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPageSubtitle.ForeColor = Color.FromArgb(119, 119, 119);
            lblPageSubtitle.Location = new Point(92, 63);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(138, 23);
            lblPageSubtitle.TabIndex = 16;
            lblPageSubtitle.Text = "System Overview";
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblPageTitle.Location = new Point(92, 23);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(211, 50);
            lblPageTitle.TabIndex = 15;
            lblPageTitle.Text = "Dashboard";
            // 
            // DashboardControl
            // 
            AccessibleName = "DashboardControl";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 244);
            Controls.Add(dgvPriorityRequests);
            Controls.Add(lblPriorityRequests);
            Controls.Add(pnlLowStock);
            Controls.Add(pnlRequests);
            Controls.Add(pnlTotalUnits);
            Controls.Add(pnlTotalDonors);
            Controls.Add(lblPageSubtitle);
            Controls.Add(lblPageTitle);
            Name = "DashboardControl";
            Size = new Size(1159, 720);
            Load += DashboardControl_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPriorityRequests).EndInit();
            pnlLowStock.ResumeLayout(false);
            pnlLowStock.PerformLayout();
            pnlRequests.ResumeLayout(false);
            pnlRequests.PerformLayout();
            pnlTotalUnits.ResumeLayout(false);
            pnlTotalUnits.PerformLayout();
            pnlTotalDonors.ResumeLayout(false);
            pnlTotalDonors.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPriorityRequests;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colAge;
        private DataGridViewTextBoxColumn colBloodType;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblPriorityRequests;
        private Panel pnlLowStock;
        private Label lblLowStock;
        private Label lblLowStockTitle;
        private Panel pnlLowStockAccent;
        private Panel pnlRequests;
        private Label lblRequests;
        private Label lblRequestsTitle;
        private Panel pnlRequestsAccent;
        private Panel pnlTotalUnits;
        private Label lblTotalUnits;
        private Label lblTotalUnitsTitle;
        private Panel pnlTotalUnitsAccent;
        private Panel pnlTotalDonors;
        private Label lblTotalDonors;
        private Label lblTotalDonorsTitle;
        private Panel pnlTotalDonorsAccent;
        private Label lblPageSubtitle;
        private Label lblPageTitle;
    }
}
