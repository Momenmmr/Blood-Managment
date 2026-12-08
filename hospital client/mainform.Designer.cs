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
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            panel2 = new Panel();
            label2 = new Label();
            pnlContent = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AccessibleName = "lblLogo";
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 0);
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
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(210, 694);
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
            button1.Location = new Point(8, 160);
            button1.Name = "button1";
            button1.Size = new Size(190, 42);
            button1.TabIndex = 1;
            button1.Text = " Dashboard";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.AccessibleName = "btnRequests";
            button2.BackColor = Color.FromArgb(23, 44, 69);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(94, 21, 30);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(146, 48, 58);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(8, 310);
            button2.Name = "button2";
            button2.Size = new Size(190, 42);
            button2.TabIndex = 2;
            button2.Text = "Connection";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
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
            button3.Location = new Point(8, 260);
            button3.Name = "button3";
            button3.Size = new Size(190, 42);
            button3.TabIndex = 3;
            button3.Text = "My Requests";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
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
            button4.Location = new Point(3, 212);
            button4.Name = "button4";
            button4.Size = new Size(182, 42);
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
            panel2.Location = new Point(13, 122);
            panel2.Name = "panel2";
            panel2.Size = new Size(180, 1);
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
            label2.Size = new Size(190, 30);
            label2.TabIndex = 1;
            label2.Text = "Blood Bank";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            pnlContent.AccessibleName = "";
            pnlContent.BackColor = Color.FromArgb(244, 243, 244);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1153, 694);
            pnlContent.TabIndex = 7;
            // 
            // mainform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(pnlContent);
            Name = "mainform";
            Size = new Size(1153, 694);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Panel panel2;
        private Label label2;
        private Panel pnlContent;
    }
}
