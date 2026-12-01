
using System;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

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

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            errorProvider.Clear();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                errorProvider.SetError(txtEmail, "Email address is required.");
                txtEmail.Focus();
                return;
            }

            if (!IsValidEmail(email))
            {
                errorProvider.SetError(txtEmail, "Enter a valid email address.");
                txtEmail.Focus();
                return;
            }

            btnResetPassword.Enabled = false;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Email = @Email", con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);

                        int emailExists = Convert.ToInt32(await cmd.ExecuteScalarAsync());

                        if (emailExists == 0)
                        {
                            MessageBox.Show(
                                this,
                                "This email address is not registered.",
                                "Reset Password",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (Form passwordForm = new Form())
                    {
                        passwordForm.Text = "Change Password";
                        passwordForm.Size = new System.Drawing.Size(350, 220);
                        passwordForm.StartPosition = FormStartPosition.CenterParent;
                        passwordForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                        passwordForm.MaximizeBox = false;
                        passwordForm.MinimizeBox = false;

                        Label lblNew = new Label
                        {
                            Text = "New Password:",
                            Left = 20,
                            Top = 20,
                            Width = 120
                        };

                        TextBox txtNew = new TextBox
                        {
                            Left = 145,
                            Top = 17,
                            Width = 160,
                            PasswordChar = '*'
                        };

                        Label lblConfirm = new Label
                        {
                            Text = "Confirm Password:",
                            Left = 20,
                            Top = 65,
                            Width = 120
                        };

                        TextBox txtConfirm = new TextBox
                        {
                            Left = 145,
                            Top = 62,
                            Width = 160,
                            PasswordChar = '*'
                        };

                        Button btnSave = new Button
                        {
                            Text = "Save Password",
                            Left = 105,
                            Top = 115,
                            Width = 130,
                            DialogResult = DialogResult.OK
                        };

                        passwordForm.Controls.Add(lblNew);
                        passwordForm.Controls.Add(txtNew);
                        passwordForm.Controls.Add(lblConfirm);
                        passwordForm.Controls.Add(txtConfirm);
                        passwordForm.Controls.Add(btnSave);

                        passwordForm.AcceptButton = btnSave;

                        while (true)
                        {
                            if (passwordForm.ShowDialog(this) != DialogResult.OK)
                                return;

                            if (txtNew.Text.Length < 8)
                            {
                                MessageBox.Show(
                                    "Password must be at least 8 characters.");
                                continue;
                            }

                            if (txtNew.Text != txtConfirm.Text)
                            {
                                MessageBox.Show("Passwords do not match.");
                                continue;
                            }

                            break;
                        }

                        using (SqlCommand updateCmd = new SqlCommand(
                            "UPDATE Users SET Password = @Password WHERE Email = @Email", con))
                        {
                            updateCmd.Parameters.AddWithValue("@Password", txtNew.Text);
                            updateCmd.Parameters.AddWithValue("@Email", email);

                            await updateCmd.ExecuteNonQueryAsync();
                        }
                    }
                }

                MessageBox.Show(
                    this,
                    "Your password has been changed successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    this,
                    "Database error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "An error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnResetPassword.Enabled = true;
                }
            }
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
            pnlResetContent.Left = Math.Max(0,
                (pnlReset.ClientSize.Width - pnlResetContent.Width) / 2);

            pnlResetContent.Top = Math.Max(0,
                (pnlReset.ClientSize.Height - pnlResetContent.Height) / 2);
        }

        private static bool IsValidEmail(string value)
        {
            try
            {
                MailAddress address = new(value.Trim());

                return address.Address.Equals(
                    value.Trim(), StringComparison.OrdinalIgnoreCase)
                    && value.Count(character => character == '@') == 1;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {
        }

        private void pnlReset_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}