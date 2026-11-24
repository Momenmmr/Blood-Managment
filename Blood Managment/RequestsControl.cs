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

        private void RefreshRequests()
        {
            RefreshSummaryCards();

            string search = txtSearchRequests.Text.Trim();
            string bloodType = cmbBloodType.SelectedItem?.ToString() ?? "All";
            string status = cmbStatus.SelectedItem?.ToString() ?? "All";

            dgvRequests.Rows.Clear();

            foreach (RequestItem request in SharedData.Requests)
            {
                bool matchesSearch = string.IsNullOrWhiteSpace(search) ||
                    request.RequestId.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    request.PatientName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    request.Hospital.Contains(search, StringComparison.OrdinalIgnoreCase);
                bool matchesBloodType = bloodType == "All" || request.BloodType == bloodType;
                bool matchesStatus = status == "All" || request.Status == status;

                if (matchesSearch && matchesBloodType && matchesStatus)
                {
                    dgvRequests.Rows.Add(
                        request.RequestId,
                        request.PatientName,
                        request.Hospital,
                        request.BloodType,
                        request.UnitsRequired,
                        request.RequestDate,
                        request.Priority,
                        request.Status);
                }
            }
        }

        private void RefreshSummaryCards()
        {
            lblTotalRequestsValue.Text = SharedData.Requests.Count.ToString();
            lblPendingRequestsValue.Text = SharedData.Requests.Count(request => request.Status == "Pending").ToString();
            lblApprovedRequestsValue.Text = SharedData.Requests.Count(request => request.Status == "Approved").ToString();
            lblUrgentRequestsValue.Text = SharedData.Requests.Count(request => request.Priority == "Urgent").ToString();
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

            SharedData.Requests.Add(new RequestItem(
                $"REQ-{SharedData.Requests.Count + 1:000}",
                patientNameTextBox.Text.Trim(),
                hospitalTextBox.Text.Trim(),
                bloodTypeComboBox.Text,
                (int)unitsNumericUpDown.Value,
                DateTime.Now.ToString("yyyy-MM-dd"),
                priorityComboBox.Text,
                statusComboBox.Text));

            RefreshRequests();
            SharedData.NotifyDataChanged();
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
            ComboBox bloodTypeComboBox = CreateDialogComboBox("bloodTypeComboBox", 25, 165, new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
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
            ComboBox priorityComboBox = CreateDialogComboBox("priorityComboBox", 220, 105, new[] { "Normal", "Urgent" });
            Label statusLabel = CreateDialogLabel("Status", 25, 210);
            ComboBox statusComboBox = CreateDialogComboBox("statusComboBox", 25, 235, new[] { "Pending", "Approved", "Fulfilled", "Rejected" });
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
                if (string.IsNullOrWhiteSpace(patientNameTextBox.Text) || string.IsNullOrWhiteSpace(hospitalTextBox.Text))
                {
                    MessageBox.Show(dialog, "Patient Name and Hospital are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dialog.DialogResult = DialogResult.None;
                }
            };

            dialog.AcceptButton = saveButton;
            dialog.Controls.AddRange(new Control[]
            {
                patientNameLabel, patientNameTextBox, hospitalLabel, hospitalTextBox,
                bloodTypeLabel, bloodTypeComboBox, unitsLabel, unitsNumericUpDown,
                priorityLabel, priorityComboBox, statusLabel, statusComboBox, saveButton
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

    }
}
