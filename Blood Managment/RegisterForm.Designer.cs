namespace Blood_Managment
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            pnlBranding = new Panel();
            lblBrandName = new Label();
            pnlRegistration = new Panel();
            pnlRegistrationContent = new Panel();
            lnkSignIn = new LinkLabel();
            lblSignInPrompt = new Label();
            btnRegister = new Button();
            chkShowPassword = new CheckBox();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            lblCreateAccount = new Label();
            errorProvider = new ErrorProvider(components);
            pnlBranding.SuspendLayout();
            pnlRegistration.SuspendLayout();
            pnlRegistrationContent.SuspendLayout();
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
            pnlBranding.Size = new Size(440, 760);
            pnlBranding.TabIndex = 0;
            // 
            // lblBrandName
            // 
            lblBrandName.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Location = new Point(27, 249);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Size = new Size(363, 166);
            lblBrandName.TabIndex = 0;
            lblBrandName.Text = "BLOOD BANK\r\nMANAGEMENT SYSTEM";
            lblBrandName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlRegistration
            // 
            pnlRegistration.BackColor = Color.FromArgb(244, 243, 244);
            pnlRegistration.Controls.Add(pnlRegistrationContent);
            pnlRegistration.Dock = DockStyle.Fill;
            pnlRegistration.Location = new Point(440, 0);
            pnlRegistration.Name = "pnlRegistration";
            pnlRegistration.Size = new Size(760, 760);
            pnlRegistration.TabIndex = 1;
            pnlRegistration.Paint += pnlRegistration_Paint;
            // 
            // pnlRegistrationContent
            // 
            pnlRegistrationContent.Anchor = AnchorStyles.None;
            pnlRegistrationContent.BackColor = Color.White;
            pnlRegistrationContent.BorderStyle = BorderStyle.FixedSingle;
            pnlRegistrationContent.Controls.Add(lnkSignIn);
            pnlRegistrationContent.Controls.Add(lblSignInPrompt);
            pnlRegistrationContent.Controls.Add(btnRegister);
            pnlRegistrationContent.Controls.Add(chkShowPassword);
            pnlRegistrationContent.Controls.Add(txtConfirmPassword);
            pnlRegistrationContent.Controls.Add(lblConfirmPassword);
            pnlRegistrationContent.Controls.Add(txtPassword);
            pnlRegistrationContent.Controls.Add(lblPassword);
            pnlRegistrationContent.Controls.Add(txtPhone);
            pnlRegistrationContent.Controls.Add(lblPhone);
            pnlRegistrationContent.Controls.Add(txtEmail);
            pnlRegistrationContent.Controls.Add(lblEmail);
            pnlRegistrationContent.Controls.Add(txtUsername);
            pnlRegistrationContent.Controls.Add(lblUsername);
            pnlRegistrationContent.Controls.Add(txtFullName);
            pnlRegistrationContent.Controls.Add(lblFullName);
            pnlRegistrationContent.Controls.Add(lblCreateAccount);
            pnlRegistrationContent.Location = new Point(190, 30);
            pnlRegistrationContent.Name = "pnlRegistrationContent";
            pnlRegistrationContent.Size = new Size(380, 700);
            pnlRegistrationContent.TabIndex = 0;
            // 
            // lnkSignIn
            // 
            lnkSignIn.AutoSize = true;
            lnkSignIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnkSignIn.LinkColor = Color.FromArgb(165, 42, 50);
            lnkSignIn.Location = new Point(205, 627);
            lnkSignIn.Name = "lnkSignIn";
            lnkSignIn.Size = new Size(57, 20);
            lnkSignIn.TabIndex = 17;
            lnkSignIn.TabStop = true;
            lnkSignIn.Text = "Sign In";
            lnkSignIn.LinkClicked += lnkSignIn_LinkClicked;
            // 
            // lblSignInPrompt
            // 
            lblSignInPrompt.AutoSize = true;
            lblSignInPrompt.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSignInPrompt.ForeColor = Color.FromArgb(119, 119, 119);
            lblSignInPrompt.Location = new Point(68, 627);
            lblSignInPrompt.Name = "lblSignInPrompt";
            lblSignInPrompt.Size = new Size(178, 20);
            lblSignInPrompt.TabIndex = 16;
            lblSignInPrompt.Text = "Already have an account?";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(165, 42, 50);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(125, 30, 38);
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 55, 64);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(48, 560);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(281, 44);
            btnRegister.TabIndex = 15;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.ForeColor = Color.FromArgb(119, 119, 119);
            chkShowPassword.Location = new Point(48, 526);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(126, 23);
            chkShowPassword.TabIndex = 14;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.Location = new Point(48, 480);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PlaceholderText = "Confirm your password";
            txtConfirmPassword.Size = new Size(281, 30);
            txtConfirmPassword.TabIndex = 13;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPassword.ForeColor = Color.FromArgb(37, 37, 37);
            lblConfirmPassword.Location = new Point(48, 455);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(137, 20);
            lblConfirmPassword.TabIndex = 12;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(48, 412);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Create a password";
            txtPassword.Size = new Size(281, 30);
            txtPassword.TabIndex = 11;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(37, 37, 37);
            lblPassword.Location = new Point(48, 387);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(76, 20);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Password";
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.Location = new Point(48, 344);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "Enter your phone number";
            txtPhone.Size = new Size(281, 30);
            txtPhone.TabIndex = 9;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.ForeColor = Color.FromArgb(37, 37, 37);
            lblPhone.Location = new Point(48, 319);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(115, 20);
            lblPhone.TabIndex = 8;
            lblPhone.Text = "Phone Number";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(48, 276);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter your email address";
            txtEmail.Size = new Size(281, 30);
            txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(37, 37, 37);
            lblEmail.Location = new Point(48, 251);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(108, 20);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email Address";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(48, 208);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Choose a username";
            txtUsername.Size = new Size(281, 30);
            txtUsername.TabIndex = 5;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(37, 37, 37);
            lblUsername.Location = new Point(48, 183);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(80, 20);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "Username";
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.Location = new Point(48, 140);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Enter your full name";
            txtFullName.Size = new Size(281, 30);
            txtFullName.TabIndex = 3;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.FromArgb(37, 37, 37);
            lblFullName.Location = new Point(48, 115);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(80, 20);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            // 
            // lblCreateAccount
            // 
            lblCreateAccount.AutoSize = true;
            lblCreateAccount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreateAccount.ForeColor = Color.FromArgb(37, 37, 37);
            lblCreateAccount.Location = new Point(48, 29);
            lblCreateAccount.Name = "lblCreateAccount";
            lblCreateAccount.Size = new Size(311, 54);
            lblCreateAccount.TabIndex = 0;
            lblCreateAccount.Text = "Create Account";
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.Icon = (Icon)resources.GetObject("errorProvider.Icon");
            // 
            // RegisterForm
            // 
            AcceptButton = btnRegister;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 244);
            ClientSize = new Size(1200, 760);
            Controls.Add(pnlRegistration);
            Controls.Add(pnlBranding);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(1000, 760);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Blood Bank Management System - Create Account";
            Load += RegisterForm_Load;
            pnlBranding.ResumeLayout(false);
            pnlRegistration.ResumeLayout(false);
            pnlRegistrationContent.ResumeLayout(false);
            pnlRegistrationContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBranding;
        private Label lblBrandName;
        private Panel pnlRegistration;
        private Panel pnlRegistrationContent;
        private LinkLabel lnkSignIn;
        private Label lblSignInPrompt;
        private Button btnRegister;
        private CheckBox chkShowPassword;
        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtPhone;
        private Label lblPhone;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtUsername;
        private Label lblUsername;
        private TextBox txtFullName;
        private Label lblFullName;
        private Label lblCreateAccount;
        private ErrorProvider errorProvider;
    }
}
