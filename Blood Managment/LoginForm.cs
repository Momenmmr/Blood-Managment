namespace Blood_Managment
{
    public partial class LoginForm : Form
    {
        private bool isOpeningMainForm;

        public event EventHandler<MainFormReadyEventArgs>? MainFormReady;

        public LoginForm()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            CenterLoginContent();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            errorProvider.Clear();

            bool isValid = true;
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider.SetError(txtUsername, "Username or email is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider.SetError(txtPassword, "Password is required.");
                isValid = false;
            }

            if (!isValid)
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    txtUsername.Focus();
                }
                else
                {
                    txtPassword.Focus();
                }

                return;
            }

            if (isOpeningMainForm)
            {
                return;
            }

            isOpeningMainForm = true;
            btnLogin.Enabled = false;

            try
            {
                MainForm mainForm = new();
                MainFormReady?.Invoke(this, new MainFormReadyEventArgs(mainForm));
            }
            catch (Exception ex)
            {
                isOpeningMainForm = false;
                btnLogin.Enabled = true;
                MessageBox.Show(this, $"The main application could not be opened.\n\n{ex.Message}", "Sign In", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void LoginForm_Resize(object? sender, EventArgs e)
        {
            pnlBranding.Width = (int)(ClientSize.Width * 0.4);
            CenterLoginContent();
        }

        private void CenterLoginContent()
        {
            pnlLoginContent.Left = Math.Max(0, (pnlLogin.ClientSize.Width - pnlLoginContent.Width) / 2);
            pnlLoginContent.Top = Math.Max(0, (pnlLogin.ClientSize.Height - pnlLoginContent.Height) / 2);
        }

        private void lnkForgotPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            using ForgotPasswordForm forgotPasswordForm = new();
            forgotPasswordForm.ShowDialog(this);
        }

        private void lnkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            using RegisterForm registerForm = new();
            registerForm.ShowDialog(this);
        }

    }

    public sealed class MainFormReadyEventArgs : EventArgs
    {
        public MainFormReadyEventArgs(MainForm mainForm)
        {
            MainForm = mainForm;
        }

        public MainForm MainForm { get; }
    }
}
