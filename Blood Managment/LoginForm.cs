
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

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

        private async void btnLogin_Click(object? sender, EventArgs e)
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

            btnLogin.Enabled = false;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    await con.OpenAsync();

                    string query = "SELECT COUNT(*) FROM Users WHERE (Username = @Username OR Email = @Username) AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                        int userCount = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                        if (userCount == 0)
                        {
                            MessageBox.Show(
                                this,
                                "Invalid username/email or password.",
                                "Sign In",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            txtPassword.Clear();
                            txtPassword.Focus();
                            return;
                        }
                    }
                }

                isOpeningMainForm = true;

                MainForm mainForm = new();
                MainFormReady?.Invoke(this, new MainFormReadyEventArgs(mainForm));
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    this,
                    "Database error: " + ex.Message,
                    "Sign In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                isOpeningMainForm = false;

                MessageBox.Show(
                    this,
                    "The main application could not be opened.\n\n" + ex.Message,
                    "Sign In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!isOpeningMainForm && !IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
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

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void pnlLogin_Paint(object sender, PaintEventArgs e)
        {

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