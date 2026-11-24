using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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

        private void RefreshDonors()
        {
            string search = txtSearchDonors.Text.Trim();
            dgvDonors.Rows.Clear();

            foreach (DonorRecord donor in SharedData.Donors)
            {
                if (!string.IsNullOrWhiteSpace(search) &&
                    !donor.DonorId.Contains(search, StringComparison.OrdinalIgnoreCase) &&
                    !donor.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                dgvDonors.Rows.Add(donor.DonorId, donor.Name, donor.Age, donor.BloodType, donor.Phone, donor.LastDonation);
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
            NumericUpDown ageNumericUpDown = (NumericUpDown)dialog.Controls["ageNumericUpDown"]!;
            ComboBox bloodTypeComboBox = (ComboBox)dialog.Controls["bloodTypeComboBox"]!;
            TextBox phoneTextBox = (TextBox)dialog.Controls["phoneTextBox"]!;

            SharedData.Donors.Add(new DonorRecord(
                idTextBox.Text.Trim(),
                nameTextBox.Text.Trim(),
                (int)ageNumericUpDown.Value,
                bloodTypeComboBox.Text,
                phoneTextBox.Text.Trim()));
            RefreshDonors();
            SharedData.NotifyDataChanged();
        }

        private void btnRecordDonation_Click(object? sender, EventArgs e)
        {
            if (SharedData.Donors.Count == 0)
            {
                MessageBox.Show(this, "Register a donor before recording a donation.", "Donation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using Form dialog = CreateDonationDialog();
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            ComboBox donorIdComboBox = (ComboBox)dialog.Controls["donorIdComboBox"]!;
            TextBox unitsTextBox = (TextBox)dialog.Controls["unitsTextBox"]!;
            DateTimePicker datePicker = (DateTimePicker)dialog.Controls["datePicker"]!;
            ComboBox statusComboBox = (ComboBox)dialog.Controls["statusComboBox"]!;
            DonorRecord donor = SharedData.Donors.First(item => item.DonorId == donorIdComboBox.Text);
            if (!int.TryParse(unitsTextBox.Text, out int units) || units <= 0)
            {
                MessageBox.Show(this, "Units Donated must be a positive number.", "Donation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string donationId = $"DON-{SharedData.Donations.Count + 1:000}";
            bool completed = statusComboBox.Text == "Completed";

            if (completed && !InventoryManager.TryCompleteDonation(donationId, donor.BloodType, units, out string error))
            {
                MessageBox.Show(this, error, "Donation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SharedData.Donations.Add(new DonationRecord(donationId, donor.DonorId, donor.BloodType, units, datePicker.Value.Date, statusComboBox.Text, completed));
            if (completed)
            {
                donor.LastDonation = datePicker.Value.ToString("yyyy-MM-dd");
            }

            MessageBox.Show(this, completed ? "Donation completed and inventory updated." : "Pending donation recorded.", "Donation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshDonors();
            SharedData.NotifyDataChanged();
        }

        private Form CreateDonorDialog()
        {
            Form dialog = CreateDialog("Register Donor", 430, 360);
            TextBox idTextBox = CreateTextBox("donorIdTextBox", 25, 45, 175);
            TextBox nameTextBox = CreateTextBox("donorNameTextBox", 220, 45, 175);
            NumericUpDown ageNumericUpDown = new()
            {
                Name = "ageNumericUpDown", Location = new Point(25, 115), Size = new Size(175, 30), Minimum = 1, Maximum = 120, Value = 18, Font = new Font("Segoe UI", 10F)
            };
            ComboBox bloodTypeComboBox = CreateComboBox("bloodTypeComboBox", 220, 115, InventoryManager.GetAllStocks().Select(stock => stock.BloodType));
            TextBox phoneTextBox = CreateTextBox("phoneTextBox", 25, 185, 175);
            Button saveButton = CreateSaveButton("Register", 220, 250);
            dialog.Controls.AddRange(new Control[]
            {
                CreateLabel("Donor ID", 25, 20), idTextBox,
                CreateLabel("Donor Name", 220, 20), nameTextBox,
                CreateLabel("Age", 25, 90), ageNumericUpDown,
                CreateLabel("Blood Type", 220, 90), bloodTypeComboBox,
                CreateLabel("Phone", 25, 160), phoneTextBox, saveButton
            });
            saveButton.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(idTextBox.Text) || string.IsNullOrWhiteSpace(nameTextBox.Text) || string.IsNullOrWhiteSpace(phoneTextBox.Text))
                {
                    MessageBox.Show(dialog, "Donor ID, name, and phone are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dialog.DialogResult = DialogResult.None;
                }
            else if (SharedData.Donors.Any(donor => donor.DonorId.Equals(idTextBox.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show(dialog, "That Donor ID already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dialog.DialogResult = DialogResult.None;
                }
            };
            return dialog;
        }

        private Form CreateDonationDialog()
        {
            Form dialog = CreateDialog("Record Donation", 430, 390);
            ComboBox donorIdComboBox = CreateComboBox("donorIdComboBox", 25, 45, SharedData.Donors.Select(donor => donor.DonorId));
            TextBox donorNameTextBox = CreateTextBox("donorNameTextBox", 220, 45, 175);
            donorNameTextBox.ReadOnly = true;
            TextBox bloodTypeTextBox = CreateTextBox("bloodTypeTextBox", 25, 115, 175);
            bloodTypeTextBox.ReadOnly = true;
            TextBox unitsTextBox = CreateTextBox("unitsTextBox", 220, 115, 175);
            DateTimePicker datePicker = new() { Name = "datePicker", Location = new Point(25, 185), Size = new Size(175, 30), Value = DateTime.Today, Font = new Font("Segoe UI", 10F) };
            ComboBox statusComboBox = CreateComboBox("statusComboBox", 220, 185, new[] { "Pending", "Completed" });
            Button saveButton = CreateSaveButton("Save Donation", 220, 280);

            void UpdateDonorDetails()
            {
                DonorRecord donor = SharedData.Donors.First(item => item.DonorId == donorIdComboBox.Text);
                donorNameTextBox.Text = donor.Name;
                bloodTypeTextBox.Text = donor.BloodType;
            }

            donorIdComboBox.SelectedIndexChanged += (_, _) => UpdateDonorDetails();
            dialog.Controls.AddRange(new Control[]
            {
                CreateLabel("Donor ID", 25, 20), donorIdComboBox,
                CreateLabel("Donor Name", 220, 20), donorNameTextBox,
                CreateLabel("Blood Type", 25, 90), bloodTypeTextBox,
                CreateLabel("Units Donated", 220, 90), unitsTextBox,
                CreateLabel("Donation Date", 25, 160), datePicker,
                CreateLabel("Donation Status", 220, 160), statusComboBox, saveButton
            });
            saveButton.Click += (_, _) =>
            {
                if (!int.TryParse(unitsTextBox.Text, out int units) || units <= 0)
                {
                    MessageBox.Show(dialog, "Units Donated must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                Text = title, ClientSize = new Size(width, height), FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false,
                BackColor = Color.FromArgb(244, 243, 244)
            };
        }

        private static Label CreateLabel(string text, int x, int y) => new()
        {
            Text = text, Location = new Point(x, y), AutoSize = true,
            ForeColor = Color.FromArgb(37, 37, 37), Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };

        private static TextBox CreateTextBox(string name, int x, int y, int width) => new()
        {
            Name = name, Location = new Point(x, y), Size = new Size(width, 30), BackColor = Color.White, Font = new Font("Segoe UI", 10F)
        };

        private static ComboBox CreateComboBox(string name, int x, int y, IEnumerable<string> items)
        {
            ComboBox comboBox = new()
            {
                Name = name, Location = new Point(x, y), Size = new Size(175, 30), DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White, Font = new Font("Segoe UI", 10F)
            };
            comboBox.Items.AddRange(items.Cast<object>().ToArray());
            comboBox.SelectedIndex = 0;
            return comboBox;
        }

        private static Button CreateSaveButton(string text, int x, int y) => new()
        {
            Text = text, Location = new Point(x, y), Size = new Size(175, 42), BackColor = Color.FromArgb(165, 42, 50),
            ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand,
            DialogResult = DialogResult.OK
        };

    }
}
