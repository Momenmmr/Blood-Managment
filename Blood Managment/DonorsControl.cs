
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class DonorsControl : UserControl
    {
        public DonorsControl()
        {
            InitializeComponent();

            txtSearchDonors.TextChanged += txtSearchDonors_TextChanged;
            btnAddDonation.Click += btnAddDonation_Click;
            btnRecordDonation.Click += btnRecordDonation_Click;

            RefreshDonors();
        }

        private void DonorsControl_Load(object? sender, EventArgs e)
        {
            RefreshDonors();
        }

        private void txtSearchDonors_TextChanged(object? sender, EventArgs e)
        {
            RefreshDonors();
        }

        public void RefreshDonors()
        {
            try
            {
                string search = txtSearchDonors.Text.Trim();

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            d.DonorID,
                            d.DonorName,
                            d.Age,
                            d.BloodType,
                            d.Phone,
                            (
                                SELECT MAX(DonationDate)
                                FROM Donations
                                WHERE DonorID = d.DonorID
                                AND DonationStatus = 'Completed'
                            ) AS LastDonation
                        FROM Donors d
                        WHERE d.DonorID LIKE @Search
                        OR d.DonorName LIKE @Search";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dgvDonors.Rows.Clear();

                            while (reader.Read())
                            {
                                string lastDonation = "N/A";

                                if (reader["LastDonation"] != DBNull.Value)
                                {
                                    lastDonation = Convert.ToDateTime(reader["LastDonation"])
                                        .ToString("yyyy-MM-dd");
                                }

                                dgvDonors.Rows.Add(
                                    reader["DonorID"].ToString(),
                                    reader["DonorName"].ToString(),
                                    reader["Age"].ToString(),
                                    reader["BloodType"].ToString(),
                                    reader["Phone"].ToString(),
                                    lastDonation
                                );
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAddDonation_Click(object? sender, EventArgs e)
        {
            using Form dialog = CreateDonorDialog();

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            TextBox idTextBox = (TextBox)dialog.Controls["donorIdTextBox"]!;
            TextBox nameTextBox = (TextBox)dialog.Controls["donorNameTextBox"]!;
            NumericUpDown ageNumericUpDown =
                (NumericUpDown)dialog.Controls["ageNumericUpDown"]!;
            ComboBox bloodTypeComboBox =
                (ComboBox)dialog.Controls["bloodTypeComboBox"]!;
            TextBox phoneTextBox = (TextBox)dialog.Controls["phoneTextBox"]!;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        INSERT INTO Donors
                        (DonorID, DonorName, Age, BloodType, Phone)
                        VALUES
                        (@DonorID, @DonorName, @Age, @BloodType, @Phone)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DonorID", idTextBox.Text.Trim());
                        cmd.Parameters.AddWithValue("@DonorName", nameTextBox.Text.Trim());
                        cmd.Parameters.AddWithValue("@Age", (int)ageNumericUpDown.Value);
                        cmd.Parameters.AddWithValue("@BloodType", bloodTypeComboBox.Text);
                        cmd.Parameters.AddWithValue("@Phone", phoneTextBox.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Donor registered successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshDonors();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "That Donor ID already exists.",
                        "Duplicate Donor",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Database error: " + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRecordDonation_Click(object? sender, EventArgs e)
        {
            List<string> donorIds = new List<string>();

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT DonorID FROM Donors", con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            donorIds.Add(reader["DonorID"].ToString()!);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load donors: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (donorIds.Count == 0)
            {
                MessageBox.Show(
                    "Register a donor before recording a donation.",
                    "Donation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using Form dialog = CreateDonationDialog(donorIds);

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            ComboBox donorIdComboBox =
                (ComboBox)dialog.Controls["donorIdComboBox"]!;
            TextBox unitsTextBox = (TextBox)dialog.Controls["unitsTextBox"]!;
            DateTimePicker datePicker = (DateTimePicker)dialog.Controls["datePicker"]!;
            ComboBox statusComboBox = (ComboBox)dialog.Controls["statusComboBox"]!;

            if (!int.TryParse(unitsTextBox.Text, out int units) || units <= 0)
            {
                MessageBox.Show(
                    "Units Donated must be a positive number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string donorId = donorIdComboBox.Text;
            string status = statusComboBox.Text;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string bloodType;

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT BloodType FROM Donors WHERE DonorID = @DonorID", con))
                    {
                        cmd.Parameters.AddWithValue("@DonorID", donorId);

                        object? result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show(
                                "Donor was not found.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        bloodType = result.ToString()!;
                    }

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string insertQuery = @"
                                INSERT INTO Donations
                                (DonorID, BloodType, UnitsDonated, DonationDate, DonationStatus)
                                VALUES
                                (@DonorID, @BloodType, @UnitsDonated, @DonationDate, @DonationStatus)";

                            using (SqlCommand cmd =
                                new SqlCommand(insertQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DonorID", donorId);
                                cmd.Parameters.AddWithValue("@BloodType", bloodType);
                                cmd.Parameters.AddWithValue("@UnitsDonated", units);
                                cmd.Parameters.AddWithValue("@DonationDate", datePicker.Value.Date);
                                cmd.Parameters.AddWithValue("@DonationStatus", status);

                                cmd.ExecuteNonQuery();
                            }

                            if (status == "Completed")
                            {
                                string updateQuery = @"
                                    UPDATE Inventory
                                    SET AvailableUnits = AvailableUnits + @Units
                                    WHERE BloodType = @BloodType";

                                using (SqlCommand cmd =
                                    new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@Units", units);
                                    cmd.Parameters.AddWithValue("@BloodType", bloodType);

                                    int rowsAffected = cmd.ExecuteNonQuery();

                                    if (rowsAffected == 0)
                                    {
                                        throw new Exception(
                                            "The blood type was not found in Inventory.");
                                    }
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    status == "Completed"
                        ? "Donation completed and inventory updated."
                        : "Pending donation recorded.",
                    "Donation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshDonors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not record donation: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private Form CreateDonorDialog()
        {
            Form dialog = CreateDialog("Register Donor", 430, 360);

            TextBox idTextBox = CreateTextBox("donorIdTextBox", 25, 45, 175);
            TextBox nameTextBox = CreateTextBox("donorNameTextBox", 220, 45, 175);

            NumericUpDown ageNumericUpDown = new()
            {
                Name = "ageNumericUpDown",
                Location = new Point(25, 115),
                Size = new Size(175, 30),
                Minimum = 1,
                Maximum = 120,
                Value = 18,
                Font = new Font("Segoe UI", 10F)
            };

            ComboBox bloodTypeComboBox = CreateComboBox(
                "bloodTypeComboBox",
                220,
                115,
                new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });

            TextBox phoneTextBox = CreateTextBox("phoneTextBox", 25, 185, 175);
            Button saveButton = CreateSaveButton("Register", 220, 250);

            dialog.Controls.AddRange(new Control[]
            {
                CreateLabel("Donor ID", 25, 20), idTextBox,
                CreateLabel("Donor Name", 220, 20), nameTextBox,
                CreateLabel("Age", 25, 90), ageNumericUpDown,
                CreateLabel("Blood Type", 220, 90), bloodTypeComboBox,
                CreateLabel("Phone", 25, 160), phoneTextBox,
                saveButton
            });

            saveButton.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(idTextBox.Text) ||
                    string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(phoneTextBox.Text))
                {
                    MessageBox.Show(
                        dialog,
                        "Donor ID, name, and phone are required.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    dialog.DialogResult = DialogResult.None;
                }
            };

            return dialog;
        }

        private Form CreateDonationDialog(List<string> donorIds)
        {
            Form dialog = CreateDialog("Record Donation", 430, 390);

            ComboBox donorIdComboBox = CreateComboBox(
                "donorIdComboBox", 25, 45, donorIds);

            TextBox donorNameTextBox = CreateTextBox("donorNameTextBox", 220, 45, 175);
            donorNameTextBox.ReadOnly = true;

            TextBox bloodTypeTextBox = CreateTextBox("bloodTypeTextBox", 25, 115, 175);
            bloodTypeTextBox.ReadOnly = true;

            TextBox unitsTextBox = CreateTextBox("unitsTextBox", 220, 115, 175);

            DateTimePicker datePicker = new()
            {
                Name = "datePicker",
                Location = new Point(25, 185),
                Size = new Size(175, 30),
                Value = DateTime.Today,
                Font = new Font("Segoe UI", 10F)
            };

            ComboBox statusComboBox = CreateComboBox(
                "statusComboBox", 220, 185, new[] { "Pending", "Completed" });

            Button saveButton = CreateSaveButton("Save Donation", 220, 280);

            void UpdateDonorDetails()
            {
                try
                {
                    using (SqlConnection con = DatabaseConnection.GetConnection())
                    {
                        con.Open();

                        string query = @"
                            SELECT DonorName, BloodType
                            FROM Donors
                            WHERE DonorID = @DonorID";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@DonorID", donorIdComboBox.Text);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    donorNameTextBox.Text =
                                        reader["DonorName"].ToString();

                                    bloodTypeTextBox.Text =
                                        reader["BloodType"].ToString();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Could not load donor details: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            donorIdComboBox.SelectedIndexChanged += (_, _) => UpdateDonorDetails();

            dialog.Controls.AddRange(new Control[]
            {
                CreateLabel("Donor ID", 25, 20), donorIdComboBox,
                CreateLabel("Donor Name", 220, 20), donorNameTextBox,
                CreateLabel("Blood Type", 25, 90), bloodTypeTextBox,
                CreateLabel("Units Donated", 220, 90), unitsTextBox,
                CreateLabel("Donation Date", 25, 160), datePicker,
                CreateLabel("Donation Status", 220, 160), statusComboBox,
                saveButton
            });

            saveButton.Click += (_, _) =>
            {
                if (!int.TryParse(unitsTextBox.Text, out int units) || units <= 0)
                {
                    MessageBox.Show(
                        dialog,
                        "Units Donated must be a positive number.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    dialog.DialogResult = DialogResult.None;
                }
            };

            UpdateDonorDetails();

            return dialog;
        }

        private static Form CreateDialog(string title, int width, int height)
        {
            return new Form
            {
                Text = title,
                ClientSize = new Size(width, height),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(244, 243, 244)
            };
        }

        private static Label CreateLabel(string text, int x, int y) => new()
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            ForeColor = Color.FromArgb(37, 37, 37),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };

        private static TextBox CreateTextBox(string name, int x, int y, int width) => new()
        {
            Name = name,
            Location = new Point(x, y),
            Size = new Size(width, 30),
            BackColor = Color.White,
            Font = new Font("Segoe UI", 10F)
        };

        private static ComboBox CreateComboBox(
            string name, int x, int y, IEnumerable<string> items)
        {
            ComboBox comboBox = new()
            {
                Name = name,
                Location = new Point(x, y),
                Size = new Size(175, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };

            comboBox.Items.AddRange(items.Cast<object>().ToArray());

            if (comboBox.Items.Count > 0)
            {
                comboBox.SelectedIndex = 0;
            }

            return comboBox;
        }

        private static Button CreateSaveButton(string text, int x, int y) => new()
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(175, 42),
            BackColor = Color.FromArgb(165, 42, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.OK
        };
    }
}