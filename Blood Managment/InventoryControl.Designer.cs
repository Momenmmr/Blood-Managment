namespace Blood_Managment
{
    partial class InventoryControl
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

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblInventoryTitle = new Label();
            lblInventorySubtitle = new Label();
            pnlTotalUnits = new Panel();
            lblTotalUnitsValue = new Label();
            lblTotalUnitsTitle = new Label();
            pnlTotalUnitsAccent = new Panel();
            pnlAvailableUnits = new Panel();
            lblAvailableUnitsValue = new Label();
            lblAvailableUnitsTitle = new Label();
            pnlAvailableUnitsAccent = new Panel();
            pnlReservedUnits = new Panel();
            lblReservedUnitsValue = new Label();
            lblReservedUnitsTitle = new Label();
            pnlReservedUnitsAccent = new Panel();
            pnlLowStockTypes = new Panel();
            lblLowStockTypesValue = new Label();
            lblLowStockTypesTitle = new Label();
            pnlLowStockTypesAccent = new Panel();
            lblBloodStockOverview = new Label();
            lblSearchInventory = new Label();
            txtSearchInventory = new TextBox();
            dgvInventory = new DataGridView();
            colBloodType = new DataGridViewTextBoxColumn();
            colAvailableUnits = new DataGridViewTextBoxColumn();
            colReservedUnits = new DataGridViewTextBoxColumn();
            colTotalUnits = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlTotalUnits.SuspendLayout();
            pnlAvailableUnits.SuspendLayout();
            pnlReservedUnits.SuspendLayout();
            pnlLowStockTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            SuspendLayout();
            // 
            // lblInventoryTitle
            // 
            lblInventoryTitle.AutoSize = true;
            lblInventoryTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInventoryTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblInventoryTitle.Location = new Point(30, 30);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Size = new Size(305, 50);
            lblInventoryTitle.TabIndex = 0;
            lblInventoryTitle.Text = "Blood Inventory";
            // 
            // lblInventorySubtitle
            // 
            lblInventorySubtitle.AutoSize = true;
            lblInventorySubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInventorySubtitle.ForeColor = Color.FromArgb(119, 119, 119);
            lblInventorySubtitle.Location = new Point(30, 72);
            lblInventorySubtitle.Name = "lblInventorySubtitle";
            lblInventorySubtitle.Size = new Size(280, 23);
            lblInventorySubtitle.TabIndex = 1;
            lblInventorySubtitle.Text = "Monitor blood units and availability";
            // 
            // pnlTotalUnits
            // 
            pnlTotalUnits.BackColor = Color.White;
            pnlTotalUnits.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalUnits.Controls.Add(lblTotalUnitsValue);
            pnlTotalUnits.Controls.Add(lblTotalUnitsTitle);
            pnlTotalUnits.Controls.Add(pnlTotalUnitsAccent);
            pnlTotalUnits.Location = new Point(30, 115);
            pnlTotalUnits.Name = "pnlTotalUnits";
            pnlTotalUnits.Size = new Size(215, 85);
            pnlTotalUnits.TabIndex = 2;
            // 
            // lblTotalUnitsValue
            // 
            lblTotalUnitsValue.AutoSize = true;
            lblTotalUnitsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalUnitsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblTotalUnitsValue.Location = new Point(20, 30);
            lblTotalUnitsValue.Name = "lblTotalUnitsValue";
            lblTotalUnitsValue.Size = new Size(46, 54);
            lblTotalUnitsValue.TabIndex = 1;
            lblTotalUnitsValue.Text = "0";
            // 
            // lblTotalUnitsTitle
            // 
            lblTotalUnitsTitle.AutoSize = true;
            lblTotalUnitsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalUnitsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblTotalUnitsTitle.Location = new Point(24, 10);
            lblTotalUnitsTitle.Name = "lblTotalUnitsTitle";
            lblTotalUnitsTitle.Size = new Size(90, 23);
            lblTotalUnitsTitle.TabIndex = 0;
            lblTotalUnitsTitle.Text = "Total Units";
            // 
            // pnlTotalUnitsAccent
            // 
            pnlTotalUnitsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlTotalUnitsAccent.Dock = DockStyle.Left;
            pnlTotalUnitsAccent.Location = new Point(0, 0);
            pnlTotalUnitsAccent.Name = "pnlTotalUnitsAccent";
            pnlTotalUnitsAccent.Size = new Size(5, 83);
            pnlTotalUnitsAccent.TabIndex = 2;
            // 
            // pnlAvailableUnits
            // 
            pnlAvailableUnits.BackColor = Color.White;
            pnlAvailableUnits.BorderStyle = BorderStyle.FixedSingle;
            pnlAvailableUnits.Controls.Add(lblAvailableUnitsValue);
            pnlAvailableUnits.Controls.Add(lblAvailableUnitsTitle);
            pnlAvailableUnits.Controls.Add(pnlAvailableUnitsAccent);
            pnlAvailableUnits.Location = new Point(260, 115);
            pnlAvailableUnits.Name = "pnlAvailableUnits";
            pnlAvailableUnits.Size = new Size(215, 85);
            pnlAvailableUnits.TabIndex = 3;
            // 
            // lblAvailableUnitsValue
            // 
            lblAvailableUnitsValue.AutoSize = true;
            lblAvailableUnitsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailableUnitsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblAvailableUnitsValue.Location = new Point(20, 30);
            lblAvailableUnitsValue.Name = "lblAvailableUnitsValue";
            lblAvailableUnitsValue.Size = new Size(46, 54);
            lblAvailableUnitsValue.TabIndex = 1;
            lblAvailableUnitsValue.Text = "0";
            // 
            // lblAvailableUnitsTitle
            // 
            lblAvailableUnitsTitle.AutoSize = true;
            lblAvailableUnitsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailableUnitsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblAvailableUnitsTitle.Location = new Point(24, 10);
            lblAvailableUnitsTitle.Name = "lblAvailableUnitsTitle";
            lblAvailableUnitsTitle.Size = new Size(122, 23);
            lblAvailableUnitsTitle.TabIndex = 0;
            lblAvailableUnitsTitle.Text = "Available Units";
            // 
            // pnlAvailableUnitsAccent
            // 
            pnlAvailableUnitsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlAvailableUnitsAccent.Dock = DockStyle.Left;
            pnlAvailableUnitsAccent.Location = new Point(0, 0);
            pnlAvailableUnitsAccent.Name = "pnlAvailableUnitsAccent";
            pnlAvailableUnitsAccent.Size = new Size(5, 83);
            pnlAvailableUnitsAccent.TabIndex = 2;
            // 
            // pnlReservedUnits
            // 
            pnlReservedUnits.BackColor = Color.White;
            pnlReservedUnits.BorderStyle = BorderStyle.FixedSingle;
            pnlReservedUnits.Controls.Add(lblReservedUnitsValue);
            pnlReservedUnits.Controls.Add(lblReservedUnitsTitle);
            pnlReservedUnits.Controls.Add(pnlReservedUnitsAccent);
            pnlReservedUnits.Location = new Point(490, 115);
            pnlReservedUnits.Name = "pnlReservedUnits";
            pnlReservedUnits.Size = new Size(215, 85);
            pnlReservedUnits.TabIndex = 4;
            // 
            // lblReservedUnitsValue
            // 
            lblReservedUnitsValue.AutoSize = true;
            lblReservedUnitsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReservedUnitsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblReservedUnitsValue.Location = new Point(20, 30);
            lblReservedUnitsValue.Name = "lblReservedUnitsValue";
            lblReservedUnitsValue.Size = new Size(46, 54);
            lblReservedUnitsValue.TabIndex = 1;
            lblReservedUnitsValue.Text = "0";
            // 
            // lblReservedUnitsTitle
            // 
            lblReservedUnitsTitle.AutoSize = true;
            lblReservedUnitsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReservedUnitsTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblReservedUnitsTitle.Location = new Point(24, 10);
            lblReservedUnitsTitle.Name = "lblReservedUnitsTitle";
            lblReservedUnitsTitle.Size = new Size(122, 23);
            lblReservedUnitsTitle.TabIndex = 0;
            lblReservedUnitsTitle.Text = "Reserved Units";
            // 
            // pnlReservedUnitsAccent
            // 
            pnlReservedUnitsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlReservedUnitsAccent.Dock = DockStyle.Left;
            pnlReservedUnitsAccent.Location = new Point(0, 0);
            pnlReservedUnitsAccent.Name = "pnlReservedUnitsAccent";
            pnlReservedUnitsAccent.Size = new Size(5, 83);
            pnlReservedUnitsAccent.TabIndex = 2;
            // 
            // pnlLowStockTypes
            // 
            pnlLowStockTypes.BackColor = Color.White;
            pnlLowStockTypes.BorderStyle = BorderStyle.FixedSingle;
            pnlLowStockTypes.Controls.Add(lblLowStockTypesValue);
            pnlLowStockTypes.Controls.Add(lblLowStockTypesTitle);
            pnlLowStockTypes.Controls.Add(pnlLowStockTypesAccent);
            pnlLowStockTypes.Location = new Point(720, 115);
            pnlLowStockTypes.Name = "pnlLowStockTypes";
            pnlLowStockTypes.Size = new Size(215, 85);
            pnlLowStockTypes.TabIndex = 5;
            // 
            // lblLowStockTypesValue
            // 
            lblLowStockTypesValue.AutoSize = true;
            lblLowStockTypesValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowStockTypesValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblLowStockTypesValue.Location = new Point(20, 30);
            lblLowStockTypesValue.Name = "lblLowStockTypesValue";
            lblLowStockTypesValue.Size = new Size(46, 54);
            lblLowStockTypesValue.TabIndex = 1;
            lblLowStockTypesValue.Text = "0";
            // 
            // lblLowStockTypesTitle
            // 
            lblLowStockTypesTitle.AutoSize = true;
            lblLowStockTypesTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLowStockTypesTitle.ForeColor = Color.FromArgb(85, 85, 85);
            lblLowStockTypesTitle.Location = new Point(24, 10);
            lblLowStockTypesTitle.Name = "lblLowStockTypesTitle";
            lblLowStockTypesTitle.Size = new Size(132, 23);
            lblLowStockTypesTitle.TabIndex = 0;
            lblLowStockTypesTitle.Text = "Low Stock Types";
            // 
            // pnlLowStockTypesAccent
            // 
            pnlLowStockTypesAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlLowStockTypesAccent.Dock = DockStyle.Left;
            pnlLowStockTypesAccent.Location = new Point(0, 0);
            pnlLowStockTypesAccent.Name = "pnlLowStockTypesAccent";
            pnlLowStockTypesAccent.Size = new Size(5, 83);
            pnlLowStockTypesAccent.TabIndex = 2;
            // 
            // lblBloodStockOverview
            // 
            lblBloodStockOverview.AutoSize = true;
            lblBloodStockOverview.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBloodStockOverview.ForeColor = Color.FromArgb(37, 37, 37);
            lblBloodStockOverview.Location = new Point(30, 225);
            lblBloodStockOverview.Name = "lblBloodStockOverview";
            lblBloodStockOverview.Size = new Size(240, 30);
            lblBloodStockOverview.TabIndex = 6;
            lblBloodStockOverview.Text = "Blood Stock Overview";
            // 
            // lblSearchInventory
            // 
            lblSearchInventory.AutoSize = true;
            lblSearchInventory.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchInventory.ForeColor = Color.FromArgb(37, 37, 37);
            lblSearchInventory.Location = new Point(30, 260);
            lblSearchInventory.Name = "lblSearchInventory";
            lblSearchInventory.Size = new Size(63, 23);
            lblSearchInventory.TabIndex = 7;
            lblSearchInventory.Text = "Search";
            // 
            // txtSearchInventory
            // 
            txtSearchInventory.BackColor = Color.White;
            txtSearchInventory.BorderStyle = BorderStyle.FixedSingle;
            txtSearchInventory.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchInventory.ForeColor = Color.FromArgb(51, 51, 51);
            txtSearchInventory.Location = new Point(30, 285);
            txtSearchInventory.Name = "txtSearchInventory";
            txtSearchInventory.PlaceholderText = "Search blood type...";
            txtSearchInventory.Size = new Size(360, 30);
            txtSearchInventory.TabIndex = 8;
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 245, 246);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(51, 51, 51);
            dgvInventory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(240, 238, 240);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(37, 37, 37);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(240, 238, 240);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(37, 37, 37);
            dgvInventory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInventory.ColumnHeadersHeight = 42;
            dgvInventory.Columns.AddRange(new DataGridViewColumn[] { colBloodType, colAvailableUnits, colReservedUnits, colTotalUnits, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(51, 51, 51);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(243, 218, 221);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(37, 37, 37);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvInventory.DefaultCellStyle = dataGridViewCellStyle3;
            dgvInventory.EnableHeadersVisualStyles = false;
            dgvInventory.GridColor = Color.FromArgb(229, 225, 226);
            dgvInventory.Location = new Point(30, 340);
            dgvInventory.MultiSelect = false;
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersVisible = false;
            dgvInventory.RowHeadersWidth = 51;
            dgvInventory.RowTemplate.Height = 38;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(960, 230);
            dgvInventory.TabIndex = 10;
            // 
            // colBloodType
            // 
            colBloodType.HeaderText = "Blood Type";
            colBloodType.MinimumWidth = 6;
            colBloodType.Name = "colBloodType";
            colBloodType.ReadOnly = true;
            // 
            // colAvailableUnits
            // 
            colAvailableUnits.HeaderText = "Available Units";
            colAvailableUnits.MinimumWidth = 6;
            colAvailableUnits.Name = "colAvailableUnits";
            colAvailableUnits.ReadOnly = true;
            // 
            // colReservedUnits
            // 
            colReservedUnits.HeaderText = "Reserved Units";
            colReservedUnits.MinimumWidth = 6;
            colReservedUnits.Name = "colReservedUnits";
            colReservedUnits.ReadOnly = true;
            // 
            // colTotalUnits
            // 
            colTotalUnits.HeaderText = "Total Units";
            colTotalUnits.MinimumWidth = 6;
            colTotalUnits.Name = "colTotalUnits";
            colTotalUnits.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // InventoryControl
            // 
            AccessibleName = "InventoryControl";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 244);
            Controls.Add(dgvInventory);
            Controls.Add(txtSearchInventory);
            Controls.Add(lblSearchInventory);
            Controls.Add(lblBloodStockOverview);
            Controls.Add(pnlLowStockTypes);
            Controls.Add(pnlReservedUnits);
            Controls.Add(pnlAvailableUnits);
            Controls.Add(pnlTotalUnits);
            Controls.Add(lblInventorySubtitle);
            Controls.Add(lblInventoryTitle);
            Name = "InventoryControl";
            Size = new Size(1020, 606);
            pnlTotalUnits.ResumeLayout(false);
            pnlTotalUnits.PerformLayout();
            pnlAvailableUnits.ResumeLayout(false);
            pnlAvailableUnits.PerformLayout();
            pnlReservedUnits.ResumeLayout(false);
            pnlReservedUnits.PerformLayout();
            pnlLowStockTypes.ResumeLayout(false);
            pnlLowStockTypes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInventoryTitle;
        private Label lblInventorySubtitle;
        private Panel pnlTotalUnits;
        private Label lblTotalUnitsValue;
        private Label lblTotalUnitsTitle;
        private Panel pnlTotalUnitsAccent;
        private Panel pnlAvailableUnits;
        private Label lblAvailableUnitsValue;
        private Label lblAvailableUnitsTitle;
        private Panel pnlAvailableUnitsAccent;
        private Panel pnlReservedUnits;
        private Label lblReservedUnitsValue;
        private Label lblReservedUnitsTitle;
        private Panel pnlReservedUnitsAccent;
        private Panel pnlLowStockTypes;
        private Label lblLowStockTypesValue;
        private Label lblLowStockTypesTitle;
        private Panel pnlLowStockTypesAccent;
        private Label lblBloodStockOverview;
        private Label lblSearchInventory;
        private TextBox txtSearchInventory;
        private DataGridView dgvInventory;
        private DataGridViewTextBoxColumn colBloodType;
        private DataGridViewTextBoxColumn colAvailableUnits;
        private DataGridViewTextBoxColumn colReservedUnits;
        private DataGridViewTextBoxColumn colTotalUnits;
        private DataGridViewTextBoxColumn colStatus;
    }
}
