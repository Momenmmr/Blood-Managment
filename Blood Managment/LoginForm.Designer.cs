namespace Blood_Managment
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            pnlBranding = new Panel();
            pnlDecorativeLine = new Panel();
            lblWelcome = new Label();
            lblBrandName = new Label();
            pnlLogin = new Panel();
            pnlLoginContent = new Panel();
            lnkRegister = new LinkLabel();
            lblRegisterPrompt = new Label();
            btnLogin = new Button();
            lnkForgotPassword = new LinkLabel();
            chkRememberMe = new CheckBox();
            chkShowPassword = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblSignIn = new Label();
            errorProvider = new ErrorProvider(components);
            pnlBranding.SuspendLayout();
            pnlLogin.SuspendLayout();
            pnlLoginContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // pnlBranding
            // 
            pnlBranding.BackColor = Color.FromArgb(116, 27, 37);
            pnlBranding.Controls.Add(pnlDecorativeLine);
            pnlBranding.Controls.Add(lblWelcome);
            pnlBranding.Controls.Add(lblBrandName);
            pnlBranding.Dock = DockStyle.Left;
            pnlBranding.Location = new Point(0, 0);
            pnlBranding.Name = "pnlBranding";
            pnlBranding.Size = new Size(440, 680);
            pnlBranding.TabIndex = 0;
            // 
            // pnlDecorativeLine
            // 
            pnlDecorativeLine.BackColor = Color.FromArgb(205, 124, 132);
            pnlDecorativeLine.Location = new Point(48, 371);
            pnlDecorativeLine.Name = "pnlDecorativeLine";
            pnlDecorativeLine.Size = new Size(80, 3);
            pnlDecorativeLine.TabIndex = 4;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(44, 325);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(310, 54);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Welcome Back!";
            // 
            // lblBrandName
            // 
            lblBrandName.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Location = new Point(48, 218);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Size = new Size(330, 66);
            lblBrandName.TabIndex = 1;
            lblBrandName.Text = "BLOOD BANK\r\nMANAGEMENT SYSTEM";
            lblBrandName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.FromArgb(244, 243, 244);
            pnlLogin.Controls.Add(pnlLoginContent);
            pnlLogin.Dock = DockStyle.Fill;
            pnlLogin.Location = new Point(440, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(760, 680);
            pnlLogin.TabIndex = 1;
            pnlLogin.Paint += pnlLogin_Paint;
            // 
            // pnlLoginContent
            // 
            pnlLoginContent.Anchor = AnchorStyles.None;
            pnlLoginContent.BackColor = Color.White;
            pnlLoginContent.BorderStyle = BorderStyle.FixedSingle;
            pnlLoginContent.Controls.Add(lnkRegister);
            pnlLoginContent.Controls.Add(lblRegisterPrompt);
            pnlLoginContent.Controls.Add(btnLogin);
            pnlLoginContent.Controls.Add(lnkForgotPassword);
            pnlLoginContent.Controls.Add(chkRememberMe);
            pnlLoginContent.Controls.Add(chkShowPassword);
            pnlLoginContent.Controls.Add(txtPassword);
            pnlLoginContent.Controls.Add(lblPassword);
            pnlLoginContent.Controls.Add(txtUsername);
            pnlLoginContent.Controls.Add(lblUsername);
            pnlLoginContent.Controls.Add(lblSignIn);
            pnlLoginContent.Location = new Point(190, 70);
            pnlLoginContent.Name = "pnlLoginContent";
            pnlLoginContent.Size = new Size(380, 540);
            pnlLoginContent.TabIndex = 0;
            // 
            // lnkRegister
            // 
            lnkRegister.AutoSize = true;
            lnkRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnkRegister.LinkColor = Color.FromArgb(165, 42, 50);
            lnkRegister.Location = new Point(199, 470);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(134, 20);
            lnkRegister.TabIndex = 11;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "Create an account";
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
            // 
            // lblRegisterPrompt
            // 
            lblRegisterPrompt.AutoSize = true;
            lblRegisterPrompt.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRegisterPrompt.ForeColor = Color.FromArgb(119, 119, 119);
            lblRegisterPrompt.Location = new Point(48, 470);
            lblRegisterPrompt.Name = "lblRegisterPrompt";
            lblRegisterPrompt.Size = new Size(163, 20);
            lblRegisterPrompt.TabIndex = 10;
            lblRegisterPrompt.Text = "Don't have an account?";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(116, 27, 37);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(94, 21, 30);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(165, 42, 50);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(48, 377);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(281, 48);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "Sign In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnkForgotPassword.LinkColor = Color.FromArgb(165, 42, 50);
            lnkForgotPassword.Location = new Point(224, 340);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(134, 20);
            lnkForgotPassword.TabIndex = 8;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Forgot Password?";
            lnkForgotPassword.LinkClicked += lnkForgotPassword_LinkClicked;
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkRememberMe.ForeColor = Color.FromArgb(85, 85, 85);
            chkRememberMe.Location = new Point(48, 339);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(129, 24);
            chkRememberMe.TabIndex = 7;
            chkRememberMe.Text = "Remember me";
            chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.ForeColor = Color.FromArgb(119, 119, 119);
            chkShowPassword.Location = new Point(48, 309);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(126, 23);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(48, 273);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(281, 30);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(37, 37, 37);
            lblPassword.Location = new Point(48, 248);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(76, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(48, 205);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter your username or email";
            txtUsername.Size = new Size(281, 30);
            txtUsername.TabIndex = 3;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(37, 37, 37);
            lblUsername.Location = new Point(48, 180);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(141, 20);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username or Email";
            // 
            // lblSignIn
            // 
            lblSignIn.AutoSize = true;
            lblSignIn.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSignIn.ForeColor = Color.FromArgb(37, 37, 37);
            lblSignIn.Location = new Point(36, 85);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(153, 54);
            lblSignIn.TabIndex = 0;
            lblSignIn.Text = "Sign In";
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.Icon = (Icon)resources.GetObject("errorProvider.Icon");
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 244);
            ClientSize = new Size(1200, 680);
            Controls.Add(pnlLogin);
            Controls.Add(pnlBranding);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(900, 600);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Blood Bank Management System - Sign In";
            Load += LoginForm_Load;
            Resize += LoginForm_Resize;
            pnlBranding.ResumeLayout(false);
            pnlBranding.PerformLayout();
            pnlLogin.ResumeLayout(false);
            pnlLoginContent.ResumeLayout(false);
            pnlLoginContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBranding;
        private Panel pnlDecorativeLine;
        private Label lblWelcome;
        private Label lblBrandName;
        private Panel pnlLogin;
        private Panel pnlLoginContent;
        private LinkLabel lnkRegister;
        private Label lblRegisterPrompt;
        private Button btnLogin;
        private LinkLabel lnkForgotPassword;
        private CheckBox chkRememberMe;
        private CheckBox chkShowPassword;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtUsername;
        private Label lblUsername;
        private Label lblSignIn;
        private ErrorProvider errorProvider;
    }
}
