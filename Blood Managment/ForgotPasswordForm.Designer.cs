namespace Blood_Managment
{
    partial class ForgotPasswordForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForgotPasswordForm));
            pnlBranding = new Panel();
            lblBrandName = new Label();
            pnlReset = new Panel();
            pnlResetContent = new Panel();
            lnkSignIn = new LinkLabel();
            lblSignInPrompt = new Label();
            btnResetPassword = new Button();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblForgotPassword = new Label();
            errorProvider = new ErrorProvider(components);
            pnlBranding.SuspendLayout();
            pnlReset.SuspendLayout();
            pnlResetContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlBranding
            // 
            pnlBranding.BackColor = Color.FromArgb(116, 27, 37);
            pnlBranding.Controls.Add(lblBrandName);
            pnlBranding.Dock = DockStyle.Left;
            pnlBranding.Location = new Point(0, 0);
            pnlBranding.Name = "pnlBranding";
            pnlBranding.Size = new Size(440, 680);
            pnlBranding.TabIndex = 0;
            // 
            // lblBrandName
            // 
            lblBrandName.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Location = new Point(21, 215);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Size = new Size(381, 140);
            lblBrandName.TabIndex = 0;
            lblBrandName.Text = "BLOOD BANK\r\nMANAGEMENT SYSTEM";
            lblBrandName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlReset
            // 
            pnlReset.BackColor = Color.FromArgb(244, 243, 244);
            pnlReset.Controls.Add(pnlResetContent);
            pnlReset.Dock = DockStyle.Fill;
            pnlReset.Location = new Point(440, 0);
            pnlReset.Name = "pnlReset";
            pnlReset.Size = new Size(760, 680);
            pnlReset.TabIndex = 1;
            pnlReset.Paint += pnlReset_Paint;
            // 
            // pnlResetContent
            // 
            pnlResetContent.Anchor = AnchorStyles.None;
            pnlResetContent.BackColor = Color.White;
            pnlResetContent.BorderStyle = BorderStyle.FixedSingle;
            pnlResetContent.Controls.Add(lnkSignIn);
            pnlResetContent.Controls.Add(lblSignInPrompt);
            pnlResetContent.Controls.Add(btnResetPassword);
            pnlResetContent.Controls.Add(txtEmail);
            pnlResetContent.Controls.Add(lblEmail);
            pnlResetContent.Controls.Add(lblForgotPassword);
            pnlResetContent.Location = new Point(190, 70);
            pnlResetContent.Name = "pnlResetContent";
            pnlResetContent.Size = new Size(380, 540);
            pnlResetContent.TabIndex = 0;
            // 
            // lnkSignIn
            // 
            lnkSignIn.AutoSize = true;
            lnkSignIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnkSignIn.LinkColor = Color.FromArgb(165, 42, 50);
            lnkSignIn.Location = new Point(246, 383);
            lnkSignIn.Name = "lnkSignIn";
            lnkSignIn.Size = new Size(57, 20);
            lnkSignIn.TabIndex = 6;
            lnkSignIn.TabStop = true;
            lnkSignIn.Text = "Sign In";
            lnkSignIn.LinkClicked += lnkSignIn_LinkClicked;
            // 
            // lblSignInPrompt
            // 
            lblSignInPrompt.AutoSize = true;
            lblSignInPrompt.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSignInPrompt.ForeColor = Color.FromArgb(119, 119, 119);
            lblSignInPrompt.Location = new Point(60, 383);
            lblSignInPrompt.Name = "lblSignInPrompt";
            lblSignInPrompt.Size = new Size(189, 20);
            lblSignInPrompt.TabIndex = 5;
            lblSignInPrompt.Text = "Remember your password?";
            // 
            // btnResetPassword
            // 
            btnResetPassword.BackColor = Color.FromArgb(165, 42, 50);
            btnResetPassword.Cursor = Cursors.Hand;
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatAppearance.MouseDownBackColor = Color.FromArgb(125, 30, 38);
            btnResetPassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 55, 64);
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(37, 300);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(281, 44);
            btnResetPassword.TabIndex = 4;
            btnResetPassword.Text = "Reset Password";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(37, 244);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter your email address";
            txtEmail.Size = new Size(281, 30);
            txtEmail.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(37, 37, 37);
            lblEmail.Location = new Point(37, 207);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(108, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email Address";
            // 
            // lblForgotPassword
            // 
            lblForgotPassword.AutoSize = true;
            lblForgotPassword.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblForgotPassword.ForeColor = Color.FromArgb(37, 37, 37);
            lblForgotPassword.Location = new Point(22, 103);
            lblForgotPassword.Name = "lblForgotPassword";
            lblForgotPassword.Size = new Size(357, 54);
            lblForgotPassword.TabIndex = 0;
            lblForgotPassword.Text = "Forgot Password?";
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.Icon = (Icon)resources.GetObject("errorProvider.Icon");
            // 
            // ForgotPasswordForm
            // 
            AcceptButton = btnResetPassword;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 244);
            ClientSize = new Size(1200, 680);
            Controls.Add(pnlReset);
            Controls.Add(pnlBranding);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(900, 600);
            Name = "ForgotPasswordForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Blood Bank Management System - Forgot Password";
            Load += ForgotPasswordForm_Load;
            pnlBranding.ResumeLayout(false);
            pnlReset.ResumeLayout(false);
            pnlResetContent.ResumeLayout(false);
            pnlResetContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBranding;
        private Label lblBrandName;
        private Panel pnlReset;
        private Panel pnlResetContent;
        private LinkLabel lnkSignIn;
        private Label lblSignInPrompt;
        private Button btnResetPassword;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblForgotPassword;
        private ErrorProvider errorProvider;
    }
}
