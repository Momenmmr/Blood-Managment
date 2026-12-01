
using System;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class RegisterForm : Form
    {
        private const int MinimumPasswordLength = 8;

        public RegisterForm()
        {
            InitializeComponent();
            AcceptButton = btnRegister;
            CenterRegistrationContent();
        }

        private async void btnRegister_Click(object? sender, EventArgs e)
        {
            errorProvider.Clear();

            txtFullName.Text = txtFullName.Text.Trim();
            txtUsername.Text = txtUsername.Text.Trim();
            txtEmail.Text = txtEmail.Text.Trim();

            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorProvider.SetError(txtFullName, "Full name is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider.SetError(txtUsername, "Username is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "Enter a valid email address.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text) || !IsValidPhone(txtPhone.Text))
            {
                errorProvider.SetError(txtPhone, "Enter a valid phone number.");
                isValid = false;
            }

            if (txtPassword.Text.Length < MinimumPasswordLength)
            {
                errorProvider.SetError(txtPassword, $"Password must be at least {MinimumPasswordLength} characters.");
                isValid = false;
            }

            if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                errorProvider.SetError(txtConfirmPassword, "Passwords do not match.");
                isValid = false;
            }

            if (!isValid)
            {
                FocusFirstInvalidField();
                return;
            }

            btnRegister.Enabled = false;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    await con.OpenAsync();

                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username OR Email = @Email";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        checkCmd.Parameters.AddWithValue("@Email", txtEmail.Text);

                        int existingUser = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());

                        if (existingUser > 0)
                        {
                            MessageBox.Show(
                                this,
                                "Username or email already exists.",
                                "Registration",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO Users (Username, Email, Password) VALUES (@Username, @Email, @Password)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                MessageBox.Show(
                    this,
                    "Your account has been created successfully!",
                    "Registration",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    this,
                    "Database error: " + ex.Message,
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "An error occurred: " + ex.Message,
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnRegister.Enabled = true;
                }
            }
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            bool showPassword = chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = !showPassword;
            txtConfirmPassword.UseSystemPasswordChar = !showPassword;
        }

        private void lnkSignIn_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }

        private void RegisterForm_Resize(object? sender, EventArgs e)
        {
            pnlBranding.Width = (int)(ClientSize.Width * 0.4);
            CenterRegistrationContent();
        }

        private void CenterRegistrationContent()
        {
            pnlRegistrationContent.Left = Math.Max(0, (pnlRegistration.ClientSize.Width - pnlRegistrationContent.Width) / 2);
            pnlRegistrationContent.Top = Math.Max(0, (pnlRegistration.ClientSize.Height - pnlRegistrationContent.Height) / 2);
        }

        private void FocusFirstInvalidField()
        {
            Control? firstInvalidControl = new Control[]
            {
                txtFullName,
                txtUsername,
                txtEmail,
                txtPhone,
                txtPassword,
                txtConfirmPassword
            }.FirstOrDefault(control => !string.IsNullOrEmpty(errorProvider.GetError(control)));

            firstInvalidControl?.Focus();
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

        private static bool IsValidPhone(string value)
        {
            return value.Length == 11 && value.All(character => character is >= '0' and <= '9');
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
        }

        private void pnlRegistration_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}