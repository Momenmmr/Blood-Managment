
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class RequestsControl : UserControl
    {
        public RequestsControl()
        {
            InitializeComponent();

            txtSearchRequests.TextChanged += FiltersChanged;
            cmbBloodType.SelectedIndexChanged += FiltersChanged;
            cmbStatus.SelectedIndexChanged += FiltersChanged;
            btnNewRequest.Click += btnNewRequest_Click;

            RefreshRequests();
        }

        private void FiltersChanged(object? sender, EventArgs e)
        {
            RefreshRequests();
        }

        public void RefreshRequests()
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    RefreshSummaryCards(con);

                    string search = txtSearchRequests.Text.Trim();
                    string bloodType = cmbBloodType.SelectedItem?.ToString() ?? "All";
                    string status = cmbStatus.SelectedItem?.ToString() ?? "All";

                    string query = @"
                        SELECT RequestID, PatientName, Hospital, BloodType,
                               UnitsRequired, RequestDate, Priority, Status
                        FROM BloodRequests
                        WHERE
                            (@Search = ''
                            OR CAST(RequestID AS NVARCHAR(20)) LIKE @SearchPattern
                            OR PatientName LIKE @SearchPattern
                            OR Hospital LIKE @SearchPattern)
                            AND (@BloodType = 'All' OR BloodType = @BloodType)
                            AND (@Status = 'All' OR Status = @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Search", search);
                        cmd.Parameters.AddWithValue("@SearchPattern", "%" + search + "%");
                        cmd.Parameters.AddWithValue("@BloodType", bloodType);
                        cmd.Parameters.AddWithValue("@Status", status);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dgvRequests.Rows.Clear();

                            while (reader.Read())
                            {
                                dgvRequests.Rows.Add(
                                    reader["RequestID"],
                                    reader["PatientName"],
                                    reader["Hospital"],
                                    reader["BloodType"],
                                    reader["UnitsRequired"],
                                    Convert.ToDateTime(reader["RequestDate"]).ToString("yyyy-MM-dd"),
                                    reader["Priority"],
                                    reader["Status"]);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Requests Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred: " + ex.Message,
                    "Requests Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshSummaryCards(SqlConnection con)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BloodRequests", con))
            {
                lblTotalRequestsValue.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
            }

            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BloodRequests WHERE Status = @Status", con))
            {
                cmd.Parameters.AddWithValue("@Status", "Pending");
                lblPendingRequestsValue.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
            }

            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BloodRequests WHERE Status = @Status", con))
            {
                cmd.Parameters.AddWithValue("@Status", "Approved");
                lblApprovedRequestsValue.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
            }

            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BloodRequests WHERE Priority = @Priority", con))
            {
                cmd.Parameters.AddWithValue("@Priority", "Urgent");
                lblUrgentRequestsValue.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
            }
        }

        private void btnNewRequest_Click(object? sender, EventArgs e)
        {
            using Form dialog = CreateNewRequestDialog();

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            TextBox patientNameTextBox = (TextBox)dialog.Controls["patientNameTextBox"]!;
            TextBox hospitalTextBox = (TextBox)dialog.Controls["hospitalTextBox"]!;
            ComboBox bloodTypeComboBox = (ComboBox)dialog.Controls["bloodTypeComboBox"]!;
            NumericUpDown unitsNumericUpDown = (NumericUpDown)dialog.Controls["unitsNumericUpDown"]!;
            ComboBox priorityComboBox = (ComboBox)dialog.Controls["priorityComboBox"]!;
            ComboBox statusComboBox = (ComboBox)dialog.Controls["statusComboBox"]!;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        INSERT INTO BloodRequests
                        (PatientName, Hospital, BloodType, UnitsRequired, RequestDate, Priority, Status)
                        VALUES
                        (@PatientName, @Hospital, @BloodType, @UnitsRequired, @RequestDate, @Priority, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PatientName", patientNameTextBox.Text.Trim());
                        cmd.Parameters.AddWithValue("@Hospital", hospitalTextBox.Text.Trim());
                        cmd.Parameters.AddWithValue("@BloodType", bloodTypeComboBox.Text);
                        cmd.Parameters.AddWithValue("@UnitsRequired", (int)unitsNumericUpDown.Value);
                        cmd.Parameters.AddWithValue("@RequestDate", DateTime.Today);
                        cmd.Parameters.AddWithValue("@Priority", priorityComboBox.Text);
                        cmd.Parameters.AddWithValue("@Status", statusComboBox.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Blood request has been added successfully!",
                    "New Request",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshRequests();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred: " + ex.Message,
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private Form CreateNewRequestDialog()
        {
            Form dialog = new()
            {
                Text = "New Blood Request",
                ClientSize = new Size(420, 390),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(244, 243, 244)
            };

            Label patientNameLabel = CreateDialogLabel("Patient Name", 25, 20);
            TextBox patientNameTextBox = CreateDialogTextBox("patientNameTextBox", 25, 45);

            Label hospitalLabel = CreateDialogLabel("Hospital", 25, 80);
            TextBox hospitalTextBox = CreateDialogTextBox("hospitalTextBox", 25, 105);

            Label bloodTypeLabel = CreateDialogLabel("Blood Type", 25, 140);
            ComboBox bloodTypeComboBox = CreateDialogComboBox(
                "bloodTypeComboBox", 25, 165,
                new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });

            Label unitsLabel = CreateDialogLabel("Units Required", 220, 140);

            NumericUpDown unitsNumericUpDown = new()
            {
                Name = "unitsNumericUpDown",
                Location = new Point(220, 165),
                Size = new Size(165, 30),
                Minimum = 1,
                Maximum = 100,
                Value = 1,
                Font = new Font("Segoe UI", 10F)
            };

            Label priorityLabel = CreateDialogLabel("Priority", 220, 80);
            ComboBox priorityComboBox = CreateDialogComboBox(
                "priorityComboBox", 220, 105,
                new[] { "Normal", "Urgent" });

            Label statusLabel = CreateDialogLabel("Status", 25, 210);
            ComboBox statusComboBox = CreateDialogComboBox(
                "statusComboBox", 25, 235,
                new[] { "Pending", "Approved", "Fulfilled", "Rejected" });

            Button saveButton = new()
            {
                Text = "Save Request",
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(165, 42, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(220, 290),
                Size = new Size(165, 42),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            saveButton.FlatAppearance.BorderSize = 0;

            saveButton.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(patientNameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(hospitalTextBox.Text))
                {
                    MessageBox.Show(
                        dialog,
                        "Patient Name and Hospital are required.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    dialog.DialogResult = DialogResult.None;
                }
            };

            dialog.AcceptButton = saveButton;

            dialog.Controls.AddRange(new Control[]
            {
                patientNameLabel,
                patientNameTextBox,
                hospitalLabel,
                hospitalTextBox,
                bloodTypeLabel,
                bloodTypeComboBox,
                unitsLabel,
                unitsNumericUpDown,
                priorityLabel,
                priorityComboBox,
                statusLabel,
                statusComboBox,
                saveButton
            });

            return dialog;
        }

        private static Label CreateDialogLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(37, 37, 37),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
        }

        private static TextBox CreateDialogTextBox(string name, int x, int y)
        {
            return new TextBox
            {
                Name = name,
                Location = new Point(x, y),
                Size = new Size(165, 30),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
        }

        private static ComboBox CreateDialogComboBox(string name, int x, int y, string[] items)
        {
            ComboBox comboBox = new()
            {
                Name = name,
                Location = new Point(x, y),
                Size = new Size(165, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };

            comboBox.Items.AddRange(items);
            comboBox.SelectedIndex = 0;

            return comboBox;
        }

        private void RequestsControl_Load(object sender, EventArgs e)
        {
        }
    }
}