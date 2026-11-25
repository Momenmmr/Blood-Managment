using System.Net.Mail;

namespace Blood_Managment
{
    public partial class ForgotPasswordForm : Form
    {
        public ForgotPasswordForm()
        {
            InitializeComponent();
            AcceptButton = btnResetPassword;
            CenterResetContent();
        }

        private void btnResetPassword_Click(object? sender, EventArgs e)
        {
            errorProvider.Clear();
            txtEmail.Text = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "Email address is required.");
                txtEmail.Focus();
                return;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "Enter a valid email address.");
                txtEmail.Focus();
                return;
            }

            MessageBox.Show(
                this,
                "Password reset is not connected yet. No email was sent.",
                "Reset Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void lnkSignIn_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }

        private void ForgotPasswordForm_Resize(object? sender, EventArgs e)
        {
            pnlBranding.Width = (int)(ClientSize.Width * 0.4);
            CenterResetContent();
        }

        private void CenterResetContent()
        {
            pnlResetContent.Left = Math.Max(0, (pnlReset.ClientSize.Width - pnlResetContent.Width) / 2);
            pnlResetContent.Top = Math.Max(0, (pnlReset.ClientSize.Height - pnlResetContent.Height) / 2);
        }

        private static bool IsValidEmail(string value)
        {
            try
            {
                MailAddress address = new(value.Trim());
                return address.Address.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase)
                    && value.Count(character => character == '@') == 1;
            }
            catch (FormatException)
            {
                return false;
            }
        }

    }
}
