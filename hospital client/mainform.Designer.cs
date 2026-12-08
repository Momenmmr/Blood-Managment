namespace hospital_client
{
    partial class mainform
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
            label1 = new Label();
            panel1 = new Panel();
            button1 = new Button();
            button3 = new Button();
            button4 = new Button();
            panel2 = new Panel();
            label2 = new Label();
            pnlContent = new Panel();
            dashboardPage1 = new dashboardPage();
            requestBloodPage1 = new requestBloodPage();
            myRequestsPage1 = new myRequestsPage();
            panel1.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AccessibleName = "lblLogo";
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(34, 0);
            label1.Name = "label1";
            label1.Size = new Size(190, 55);
            label1.TabIndex = 0;
            label1.Text = "♡";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.AccessibleName = "pnlSidebar";
            panel1.BackColor = Color.FromArgb(23, 44, 69);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(0, 0);
            panel1.MaximumSize = new Size(280, 0);
            panel1.MinimumSize = new Size(280, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(280, 694);
            panel1.TabIndex = 6;
            // 
            // button1
            // 
            button1.AccessibleName = "btnDashboard";
            button1.BackColor = Color.FromArgb(23, 44, 69);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(94, 21, 30);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(146, 48, 58);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(14, 160);
            button1.Name = "button1";
            button1.Size = new Size(252, 42);
            button1.TabIndex = 1;
            button1.Text = " Dashboard";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.AccessibleName = "btnInventory";
            button3.BackColor = Color.FromArgb(23, 44, 69);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(94, 21, 30);
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(146, 48, 58);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(22, 258);
            button3.Name = "button3";
            button3.Size = new Size(252, 42);
            button3.TabIndex = 3;
            button3.Text = "My Requests";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.AccessibleName = "btnDonors";
            button4.BackColor = Color.FromArgb(23, 44, 69);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(94, 21, 30);
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(146, 48, 58);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(14, 210);
            button4.Name = "button4";
            button4.Size = new Size(252, 42);
            button4.TabIndex = 4;
            button4.Text = " Request Blood";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // panel2
            // 
            panel2.AccessibleName = "pnlDivider";
            panel2.BackColor = Color.FromArgb(168, 91, 98);
            panel2.Location = new Point(20, 122);
            panel2.Name = "panel2";
            panel2.Size = new Size(240, 1);
            panel2.TabIndex = 2;
            // 
            // label2
            // 
            label2.AccessibleName = "lblTitle";
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(3, 55);
            label2.Name = "label2";
            label2.Size = new Size(250, 30);
            label2.TabIndex = 1;
            label2.Text = "BloodLink";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            pnlContent.AccessibleName = "";
            pnlContent.BackColor = Color.FromArgb(244, 243, 244);
            pnlContent.Controls.Add(dashboardPage1);
            pnlContent.Controls.Add(requestBloodPage1);
            pnlContent.Controls.Add(myRequestsPage1);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(280, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(873, 694);
            pnlContent.TabIndex = 7;
            // 
            // dashboardPage1
            // 
            dashboardPage1.BackColor = Color.FromArgb(244, 246, 250);
            dashboardPage1.Dock = DockStyle.Fill;
            dashboardPage1.Location = new Point(0, 0);
            dashboardPage1.Name = "dashboardPage1";
            dashboardPage1.Padding = new Padding(0, 0, 16, 16);
            dashboardPage1.Size = new Size(873, 694);
            dashboardPage1.TabIndex = 0;
            dashboardPage1.CreateRequestClicked += button4_Click;
            dashboardPage1.Load += dashboardPage1_Load;
            // 
            // requestBloodPage1
            // 
            requestBloodPage1.BackColor = Color.FromArgb(244, 246, 250);
            requestBloodPage1.Dock = DockStyle.Fill;
            requestBloodPage1.Location = new Point(0, 0);
            requestBloodPage1.Name = "requestBloodPage1";
            requestBloodPage1.Padding = new Padding(0, 0, 16, 16);
            requestBloodPage1.Size = new Size(873, 694);
            requestBloodPage1.TabIndex = 1;
            requestBloodPage1.Visible = false;
            // 
            // myRequestsPage1
            // 
            myRequestsPage1.BackColor = Color.FromArgb(244, 246, 250);
            myRequestsPage1.Dock = DockStyle.Fill;
            myRequestsPage1.Location = new Point(0, 0);
            myRequestsPage1.Name = "myRequestsPage1";
            myRequestsPage1.Padding = new Padding(0, 0, 16, 16);
            myRequestsPage1.Size = new Size(873, 694);
            myRequestsPage1.TabIndex = 2;
            myRequestsPage1.Visible = false;
            // 
            // mainform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlContent);
            Controls.Add(panel1);
            Name = "mainform";
            Size = new Size(1153, 694);
            panel1.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Button button1;
        private Button button3;
        private Button button4;
        private Panel panel2;
        private Label label2;
        private Panel pnlContent;
        private dashboardPage dashboardPage1;
        private requestBloodPage requestBloodPage1;
        private myRequestsPage myRequestsPage1;
    }
}
