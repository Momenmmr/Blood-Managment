namespace hospital_client
{
    partial class requestBloodPage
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
            pnlForm = new Panel();
            btnSubmit = new Button();
            cmbPriority = new ComboBox();
            lblPriority = new Label();
            nudUnits = new NumericUpDown();
            lblUnits = new Label();
            cmbBloodType = new ComboBox();
            lblBloodType = new Label();
            pnlDivider = new Panel();
            txtHospitalName = new TextBox();
            lblHospitalName = new Label();
            txtPatientName = new TextBox();
            lblPatientName = new Label();
            lblRequirements = new Label();
            lblPatientInformation = new Label();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudUnits).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(23, 44, 69);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(363, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "New Blood Request";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(103, 120, 145);
            lblSubtitle.Location = new Point(26, 72);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(306, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Enter the details of the required blood.";
            // 
            // pnlForm
            // 
            pnlForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(btnSubmit);
            pnlForm.Controls.Add(cmbPriority);
            pnlForm.Controls.Add(lblPriority);
            pnlForm.Controls.Add(nudUnits);
            pnlForm.Controls.Add(lblUnits);
            pnlForm.Controls.Add(cmbBloodType);
            pnlForm.Controls.Add(lblBloodType);
            pnlForm.Controls.Add(pnlDivider);
            pnlForm.Controls.Add(txtHospitalName);
            pnlForm.Controls.Add(lblHospitalName);
            pnlForm.Controls.Add(txtPatientName);
            pnlForm.Controls.Add(lblPatientName);
            pnlForm.Controls.Add(lblRequirements);
            pnlForm.Controls.Add(lblPatientInformation);
            pnlForm.Location = new Point(26, 112);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(16);
            pnlForm.Size = new Size(850, 500);
            pnlForm.TabIndex = 2;
            // 
            // btnSubmit
            // 
            btnSubmit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSubmit.BackColor = Color.FromArgb(190, 30, 30);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(16, 422);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(818, 54);
            btnSubmit.TabIndex = 13;
            btnSubmit.Text = "Submit Request";
            btnSubmit.UseVisualStyleBackColor = false;
            // 
            // cmbPriority
            // 
            cmbPriority.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.Font = new Font("Segoe UI", 10F);
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Items.AddRange(new object[] { "Normal", "Urgent" });
            cmbPriority.Location = new Point(16, 400);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(818, 31);
            cmbPriority.TabIndex = 12;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPriority.ForeColor = Color.FromArgb(85, 101, 125);
            lblPriority.Location = new Point(16, 372);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(70, 23);
            lblPriority.TabIndex = 11;
            lblPriority.Text = "Priority";
            // 
            // nudUnits
            // 
            nudUnits.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nudUnits.Font = new Font("Segoe UI", 10F);
            nudUnits.Location = new Point(16, 335);
            nudUnits.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudUnits.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudUnits.Name = "nudUnits";
            nudUnits.Size = new Size(818, 30);
            nudUnits.TabIndex = 10;
            nudUnits.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblUnits
            // 
            lblUnits.AutoSize = true;
            lblUnits.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUnits.ForeColor = Color.FromArgb(85, 101, 125);
            lblUnits.Location = new Point(16, 307);
            lblUnits.Name = "lblUnits";
            lblUnits.Size = new Size(129, 23);
            lblUnits.TabIndex = 9;
            lblUnits.Text = "Units Required";
            // 
            // cmbBloodType
            // 
            cmbBloodType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbBloodType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBloodType.Font = new Font("Segoe UI", 10F);
            cmbBloodType.FormattingEnabled = true;
            cmbBloodType.Items.AddRange(new object[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            cmbBloodType.Location = new Point(16, 270);
            cmbBloodType.Name = "cmbBloodType";
            cmbBloodType.Size = new Size(818, 31);
            cmbBloodType.TabIndex = 8;
            // 
            // lblBloodType
            // 
            lblBloodType.AutoSize = true;
            lblBloodType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBloodType.ForeColor = Color.FromArgb(85, 101, 125);
            lblBloodType.Location = new Point(16, 242);
            lblBloodType.Name = "lblBloodType";
            lblBloodType.Size = new Size(100, 23);
            lblBloodType.TabIndex = 7;
            lblBloodType.Text = "Blood Type";
            // 
            // pnlDivider
            // 
            pnlDivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDivider.BackColor = Color.FromArgb(226, 231, 239);
            pnlDivider.Location = new Point(16, 194);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(818, 1);
            pnlDivider.TabIndex = 6;
            // 
            // txtHospitalName
            // 
            txtHospitalName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHospitalName.Font = new Font("Segoe UI", 10F);
            txtHospitalName.Location = new Point(16, 155);
            txtHospitalName.Name = "txtHospitalName";
            txtHospitalName.PlaceholderText = "Enter hospital name";
            txtHospitalName.Size = new Size(818, 30);
            txtHospitalName.TabIndex = 5;
            // 
            // lblHospitalName
            // 
            lblHospitalName.AutoSize = true;
            lblHospitalName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHospitalName.ForeColor = Color.FromArgb(85, 101, 125);
            lblHospitalName.Location = new Point(16, 127);
            lblHospitalName.Name = "lblHospitalName";
            lblHospitalName.Size = new Size(129, 23);
            lblHospitalName.TabIndex = 4;
            lblHospitalName.Text = "Hospital Name";
            // 
            // txtPatientName
            // 
            txtPatientName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPatientName.Font = new Font("Segoe UI", 10F);
            txtPatientName.Location = new Point(16, 86);
            txtPatientName.Name = "txtPatientName";
            txtPatientName.PlaceholderText = "Enter patient name";
            txtPatientName.Size = new Size(818, 30);
            txtPatientName.TabIndex = 3;
            // 
            // lblPatientName
            // 
            lblPatientName.AutoSize = true;
            lblPatientName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPatientName.ForeColor = Color.FromArgb(85, 101, 125);
            lblPatientName.Location = new Point(16, 58);
            lblPatientName.Name = "lblPatientName";
            lblPatientName.Size = new Size(119, 23);
            lblPatientName.TabIndex = 2;
            lblPatientName.Text = "Patient Name";
            // 
            // lblRequirements
            // 
            lblRequirements.AutoSize = true;
            lblRequirements.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRequirements.ForeColor = Color.FromArgb(23, 44, 69);
            lblRequirements.Location = new Point(16, 208);
            lblRequirements.Name = "lblRequirements";
            lblRequirements.Size = new Size(193, 25);
            lblRequirements.TabIndex = 1;
            lblRequirements.Text = "Blood Requirements";
            // 
            // lblPatientInformation
            // 
            lblPatientInformation.AutoSize = true;
            lblPatientInformation.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPatientInformation.ForeColor = Color.FromArgb(23, 44, 69);
            lblPatientInformation.Location = new Point(16, 18);
            lblPatientInformation.Name = "lblPatientInformation";
            lblPatientInformation.Size = new Size(188, 25);
            lblPatientInformation.TabIndex = 0;
            lblPatientInformation.Text = "Patient Information";
            // 
            // requestBloodPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            Controls.Add(pnlForm);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "requestBloodPage";
            Padding = new Padding(0, 0, 16, 16);
            Size = new Size(902, 620);
            Load += requestBloodPage_Load;
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudUnits).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlForm;
        private Button btnSubmit;
        private ComboBox cmbPriority;
        private Label lblPriority;
        private NumericUpDown nudUnits;
        private Label lblUnits;
        private ComboBox cmbBloodType;
        private Label lblBloodType;
        private Panel pnlDivider;
        private TextBox txtHospitalName;
        private Label lblHospitalName;
        private TextBox txtPatientName;
        private Label lblPatientName;
        private Label lblRequirements;
        private Label lblPatientInformation;
    }
}
