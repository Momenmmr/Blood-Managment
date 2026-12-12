
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class RequestsControl : UserControl
    {
        private int refreshRequestNumber;
        private readonly BindingSource requestBindingSource = new();

        public event EventHandler? RequestDataChanged;

        public RequestsControl()
        {
            InitializeComponent();

            dgvRequests.AutoGenerateColumns = false;
            colRequestId.DataPropertyName = "RequestID";
            colPatientName.DataPropertyName = "PatientName";
            colHospital.DataPropertyName = "Hospital";
            colRequestBloodType.DataPropertyName = "BloodType";
            colUnitsRequired.DataPropertyName = "UnitsRequired";
            colRequestDate.DataPropertyName = "RequestDate";
            colPriority.DataPropertyName = "Priority";
            colRequestStatus.DataPropertyName = "Status";
            dgvRequests.DataSource = requestBindingSource;
            Disposed += (_, _) => requestBindingSource.Dispose();

            txtSearchRequests.TextChanged += FiltersChanged;
            cmbBloodType.SelectedIndexChanged += FiltersChanged;
            cmbStatus.SelectedIndexChanged += FiltersChanged;
            btnNewRequest.Click += btnNewRequest_Click;
        }

        private async void FiltersChanged(object? sender, EventArgs e)
        {
            await RefreshRequestsAsync();
        }

        public async Task RefreshRequestsAsync()
        {
            int requestNumber = ++refreshRequestNumber;

            try
            {
                DataTable requestTable = new();
                requestTable.Columns.Add("RequestID", typeof(int));
                requestTable.Columns.Add("PatientName", typeof(string));
                requestTable.Columns.Add("Hospital", typeof(string));
                requestTable.Columns.Add("BloodType", typeof(string));
                requestTable.Columns.Add("UnitsRequired", typeof(int));
                requestTable.Columns.Add("RequestDate", typeof(string));
                requestTable.Columns.Add("Priority", typeof(string));
                requestTable.Columns.Add("Status", typeof(string));
                string search = txtSearchRequests.Text.Trim();
                string bloodType = cmbBloodType.SelectedItem?.ToString() ?? "All";
                string status = cmbStatus.SelectedItem?.ToString() ?? "All";

                using SqlConnection con = DatabaseConnection.GetConnection();
                await con.OpenAsync();

                (string total, string pending, string approved, string urgent) =
                    await RefreshSummaryCardsAsync(con);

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

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            requestTable.Rows.Add(
                                reader.GetInt32(reader.GetOrdinal("RequestID")),
                                reader["PatientName"],
                                reader["Hospital"],
                                reader["BloodType"],
                                reader.GetInt32(reader.GetOrdinal("UnitsRequired")),
                                Convert.ToDateTime(reader["RequestDate"]).ToString("yyyy-MM-dd"),
                                reader["Priority"],
                                reader["Status"]);
                        }
                    }
                }

                if (IsDisposed || requestNumber != refreshRequestNumber)
                {
                    return;
                }

                lblTotalRequestsValue.Text = total;
                lblPendingRequestsValue.Text = pending;
                lblApprovedRequestsValue.Text = approved;
                lblUrgentRequestsValue.Text = urgent;

                requestBindingSource.DataSource = requestTable;
            }
            catch (SqlException ex)
            {
                if (!IsDisposed && requestNumber == refreshRequestNumber)
                {
                    MessageBox.Show(
                        this,
                        "Database error: " + ex.Message,
                        "Requests Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && requestNumber == refreshRequestNumber)
                {
                    MessageBox.Show(
                        this,
                        "An error occurred: " + ex.Message,
                        "Requests Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private static async Task<(string Total, string Pending, string Approved, string Urgent)>
            RefreshSummaryCardsAsync(SqlConnection con)
        {
            string total;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BloodRequests", con))
            {
                total = (await cmd.ExecuteScalarAsync())?.ToString() ?? "0";
            }

            string pending;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BloodRequests WHERE Status = @Status", con))
            {
                cmd.Parameters.AddWithValue("@Status", "Pending");
                pending = (await cmd.ExecuteScalarAsync())?.ToString() ?? "0";
            }

            string approved;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BloodRequests WHERE Status = @Status", con))
            {
                cmd.Parameters.AddWithValue("@Status", "Approved");
                approved = (await cmd.ExecuteScalarAsync())?.ToString() ?? "0";
            }

            string urgent;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM BloodRequests WHERE Priority = @Priority", con))
            {
                cmd.Parameters.AddWithValue("@Priority", "Urgent");
                urgent = (await cmd.ExecuteScalarAsync())?.ToString() ?? "0";
            }

            return (total, pending, approved, urgent);
        }

        private int? GetSelectedRequestId()
        {
            if (dgvRequests.SelectedRows.Count != 1)
            {
                return null;
            }

            DataGridViewRow row = dgvRequests.SelectedRows[0];
            if (row.IsNewRow ||
                !int.TryParse(Convert.ToString(row.Cells["colRequestId"].Value), out int requestId) ||
                requestId <= 0)
            {
                return null;
            }

            return requestId;
        }

        private void dgvRequests_SelectionChanged(object? sender, EventArgs e)
        {
            bool hasValidSelection = GetSelectedRequestId() is not null;
            btnEditRequest.Enabled = hasValidSelection;
            btnDeleteRequest.Enabled = hasValidSelection;
        }

        private async void btnEditRequest_Click(object? sender, EventArgs e)
        {
            int? requestId = GetSelectedRequestId();
            if (requestId is null)
            {
                MessageBox.Show(
                    this,
                    "Select a request before editing.",
                    "No Request Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            btnEditRequest.Enabled = false;
            btnDeleteRequest.Enabled = false;

            try
            {
                RequestDetails? request = await LoadRequestAsync(requestId.Value);
                if (request is null)
                {
                    MessageBox.Show(
                        this,
                        "The selected request no longer exists. Refresh the list and try again.",
                        "Request Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await RefreshRequestsAsync();
                    return;
                }

                using Form dialog = CreateEditRequestDialog(request);
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }

                TextBox patientNameTextBox = (TextBox)dialog.Controls["patientNameTextBox"]!;
                TextBox hospitalTextBox = (TextBox)dialog.Controls["hospitalTextBox"]!;
                ComboBox bloodTypeComboBox = (ComboBox)dialog.Controls["bloodTypeComboBox"]!;
                NumericUpDown unitsNumericUpDown =
                    (NumericUpDown)dialog.Controls["unitsNumericUpDown"]!;
                ComboBox priorityComboBox = (ComboBox)dialog.Controls["priorityComboBox"]!;
                ComboBox statusComboBox = (ComboBox)dialog.Controls["statusComboBox"]!;

                using SqlConnection connection = DatabaseConnection.GetConnection();
                await connection.OpenAsync();
                using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

                RequestDetails? currentRequest = await LoadRequestAsync(
                    connection, requestId.Value, transaction, lockForUpdate: true);
                if (currentRequest is null)
                {
                    transaction.Rollback();
                    MessageBox.Show(
                        this,
                        "The selected request no longer exists. No changes were saved.",
                        "Request Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await RefreshRequestsAsync();
                    return;
                }

                if (currentRequest != request)
                {
                    transaction.Rollback();
                    MessageBox.Show(
                        this,
                        "This request changed after it was loaded. The list has been refreshed; review the latest values before editing again.",
                        "Request Changed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await RefreshRequestsAsync();
                    return;
                }

                string patientName = patientNameTextBox.Text.Trim();
                string hospital = hospitalTextBox.Text.Trim();
                bool canChangeReservationFields = IsUnreservedRequestStatus(currentRequest.Status);
                string bloodType = canChangeReservationFields
                    ? bloodTypeComboBox.Text
                    : currentRequest.BloodType;
                int unitsRequired = canChangeReservationFields
                    ? (int)unitsNumericUpDown.Value
                    : currentRequest.UnitsRequired;
                string priority = priorityComboBox.Text;
                string status = canChangeReservationFields
                    ? statusComboBox.Text
                    : currentRequest.Status;

                if (string.IsNullOrWhiteSpace(patientName) ||
                    string.IsNullOrWhiteSpace(hospital) ||
                    (canChangeReservationFields &&
                        (!IsSupportedBloodType(bloodType) ||
                         unitsRequired <= 0 ||
                         !IsUnreservedRequestStatus(status))) ||
                    (priority != "Normal" && priority != "Urgent"))
                {
                    transaction.Rollback();
                    MessageBox.Show(
                        this,
                        "Enter a patient and hospital name and a valid priority. For requests without reservations, also choose a supported blood type, positive units, and a safe status.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                const string updateQuery = @"
                    UPDATE BloodRequests
                    SET PatientName = @PatientName,
                        Hospital = @Hospital,
                        BloodType = @BloodType,
                        UnitsRequired = @UnitsRequired,
                        Priority = @Priority,
                        Status = @Status
                    WHERE RequestID = @RequestID";

                using SqlCommand command = new(updateQuery, connection, transaction);
                command.Parameters.Add("@PatientName", SqlDbType.NVarChar, 100).Value = patientName;
                command.Parameters.Add("@Hospital", SqlDbType.NVarChar, 150).Value = hospital;
                command.Parameters.Add("@BloodType", SqlDbType.NVarChar, 3).Value = bloodType;
                command.Parameters.Add("@UnitsRequired", SqlDbType.Int).Value = unitsRequired;
                command.Parameters.Add("@Priority", SqlDbType.NVarChar, 20).Value = priority;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status;
                command.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId.Value;

                int rowsAffected = await command.ExecuteNonQueryAsync();
                if (rowsAffected != 1)
                {
                    transaction.Rollback();
                    if (rowsAffected == 0)
                    {
                        MessageBox.Show(
                            this,
                            "The selected request no longer exists. No changes were saved.",
                            "Request Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        await RefreshRequestsAsync();
                        return;
                    }

                    throw new InvalidOperationException(
                        "The request update affected an unexpected number of records.");
                }

                transaction.Commit();
                RequestDataChanged?.Invoke(this, EventArgs.Empty);
                MessageBox.Show(
                    this,
                    "Blood request updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await RefreshRequestsAsync();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    this,
                    "Database error: " + ex.Message,
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Could not update request: " + ex.Message,
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    dgvRequests_SelectionChanged(this, EventArgs.Empty);
                }
            }
        }

        private async void btnDeleteRequest_Click(object? sender, EventArgs e)
        {
            int? requestId = GetSelectedRequestId();
            if (requestId is null)
            {
                MessageBox.Show(
                    this,
                    "Select a request before deleting.",
                    "No Request Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            btnEditRequest.Enabled = false;
            btnDeleteRequest.Enabled = false;

            try
            {
                RequestDetails? request = await LoadRequestAsync(requestId.Value);
                if (request is null)
                {
                    MessageBox.Show(
                        this,
                        "The selected request no longer exists. Refresh the list and try again.",
                        "Request Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await RefreshRequestsAsync();
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    FindForm(),
                    $"Delete request #{request.RequestId} for {request.PatientName} ({request.Status})? This cannot be undone.",
                    "Confirm Request Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                using SqlConnection connection = DatabaseConnection.GetConnection();
                await connection.OpenAsync();
                using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

                RequestDetails? currentRequest = await LoadRequestAsync(
                    connection, requestId.Value, transaction, lockForUpdate: true);
                if (currentRequest is null)
                {
                    transaction.Rollback();
                    MessageBox.Show(
                        this,
                        "The selected request no longer exists. No record was deleted.",
                        "Request Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await RefreshRequestsAsync();
                    return;
                }

                if (currentRequest != request)
                {
                    transaction.Rollback();
                    MessageBox.Show(
                        this,
                        "This request changed after confirmation. The list has been refreshed; review the current request before deleting it.",
                        "Request Changed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await RefreshRequestsAsync();
                    return;
                }

                if (!IsUnreservedRequestStatus(currentRequest.Status))
                {
                    transaction.Rollback();
                    MessageBox.Show(
                        this,
                        "This request may have reserved inventory, and the database does not record reservation ownership. It cannot be deleted safely; no inventory or request data was changed.",
                        "Inventory Protection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                using SqlCommand command = new(
                    "DELETE FROM BloodRequests WHERE RequestID = @RequestID",
                    connection,
                    transaction);
                command.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId.Value;
                int rowsAffected = await command.ExecuteNonQueryAsync();
                if (rowsAffected != 1)
                {
                    transaction.Rollback();
                    if (rowsAffected == 0)
                    {
                        MessageBox.Show(
                            this,
                            "The selected request no longer exists. No record was deleted.",
                            "Request Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        await RefreshRequestsAsync();
                        return;
                    }

                    throw new InvalidOperationException(
                        "The request deletion affected an unexpected number of records.");
                }

                transaction.Commit();
                RequestDataChanged?.Invoke(this, EventArgs.Empty);
                MessageBox.Show(
                    this,
                    "Blood request deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await RefreshRequestsAsync();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    this,
                    "Database error: " + ex.Message,
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Could not delete request: " + ex.Message,
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    dgvRequests_SelectionChanged(this, EventArgs.Empty);
                }
            }
        }

        private async Task<RequestDetails?> LoadRequestAsync(int requestId)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            await connection.OpenAsync();
            return await LoadRequestAsync(connection, requestId, transaction: null, lockForUpdate: false);
        }

        private static async Task<RequestDetails?> LoadRequestAsync(
            SqlConnection connection,
            int requestId,
            SqlTransaction? transaction,
            bool lockForUpdate)
        {
            string lockHint = lockForUpdate ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string query = $@"
                SELECT RequestID, PatientName, Hospital, BloodType,
                       UnitsRequired, RequestDate, Priority, Status
                FROM BloodRequests{lockHint}
                WHERE RequestID = @RequestID";

            using SqlCommand command = new(query, connection, transaction);
            command.Parameters.Add("@RequestID", SqlDbType.Int).Value = requestId;
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new RequestDetails(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4),
                reader.GetDateTime(5),
                reader.GetString(6),
                reader.GetString(7));
        }

        private static bool IsUnreservedRequestStatus(string status)
        {
            return status.Equals("Pending", StringComparison.OrdinalIgnoreCase) ||
                   status.Equals("Declined", StringComparison.OrdinalIgnoreCase) ||
                   status.Equals("Rejected", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsSupportedBloodType(string bloodType)
        {
            return bloodType is "A+" or "A-" or "B+" or "B-" or
                "AB+" or "AB-" or "O+" or "O-";
        }

        private sealed record RequestDetails(
            int RequestId,
            string PatientName,
            string Hospital,
            string BloodType,
            int UnitsRequired,
            DateTime RequestDate,
            string Priority,
            string Status);

        private async void btnNewRequest_Click(object? sender, EventArgs e)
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

            btnNewRequest.Enabled = false;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    await con.OpenAsync();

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

                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                RequestDataChanged?.Invoke(this, EventArgs.Empty);
                MessageBox.Show(
                    "Blood request has been added successfully!",
                    "New Request",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await RefreshRequestsAsync();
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
                    this,
                    "An error occurred: " + ex.Message,
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnNewRequest.Enabled = true;
                }
            }
        }

        private static Form CreateEditRequestDialog(RequestDetails request)
        {
            Form dialog = new()
            {
                Text = "Edit Blood Request",
                ClientSize = new Size(420, 455),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(244, 243, 244)
            };

            bool canChangeReservationFields = IsUnreservedRequestStatus(request.Status);
            TextBox patientNameTextBox = CreateDialogTextBox("patientNameTextBox", 25, 45);
            patientNameTextBox.MaxLength = 100;
            patientNameTextBox.Text = request.PatientName;

            TextBox hospitalTextBox = CreateDialogTextBox("hospitalTextBox", 220, 45);
            hospitalTextBox.MaxLength = 150;
            hospitalTextBox.Text = request.Hospital;

            ComboBox bloodTypeComboBox = CreateDialogComboBox(
                "bloodTypeComboBox", 25, 115,
                new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            bloodTypeComboBox.SelectedItem = request.BloodType;

            NumericUpDown unitsNumericUpDown = new()
            {
                Name = "unitsNumericUpDown",
                Location = new Point(220, 115),
                Size = new Size(165, 30),
                Minimum = Math.Min(1, request.UnitsRequired),
                Maximum = Math.Max(100, request.UnitsRequired),
                Value = request.UnitsRequired,
                Font = new Font("Segoe UI", 10F)
            };

            ComboBox priorityComboBox = CreateDialogComboBox(
                "priorityComboBox", 25, 185,
                new[] { "Normal", "Urgent" });
            priorityComboBox.SelectedItem = request.Priority;

            string[] safeStatuses = { "Pending", "Declined", "Rejected" };
            ComboBox statusComboBox = CreateDialogComboBox(
                "statusComboBox", 220, 185,
                canChangeReservationFields ? safeStatuses : new[] { request.Status });
            statusComboBox.SelectedItem = request.Status;

            bloodTypeComboBox.Enabled = canChangeReservationFields;
            unitsNumericUpDown.Enabled = canChangeReservationFields;
            statusComboBox.Enabled = canChangeReservationFields;

            Label inventoryNotice = CreateDialogLabel(
                canChangeReservationFields
                    ? "Only statuses without a stock reservation can be selected."
                    : "Inventory-related fields are locked because this request may have reserved stock.",
                25,
                235);
            inventoryNotice.MaximumSize = new Size(370, 45);
            inventoryNotice.AutoSize = true;

            Button saveButton = CreateRequestSaveButton("Save Changes", 220, 370);
            saveButton.Click += (_, _) =>
            {
                bool valid = !string.IsNullOrWhiteSpace(patientNameTextBox.Text) &&
                    !string.IsNullOrWhiteSpace(hospitalTextBox.Text) &&
                    priorityComboBox.SelectedItem is "Normal" or "Urgent";

                if (canChangeReservationFields)
                {
                    valid &= IsSupportedBloodType(bloodTypeComboBox.Text) &&
                        unitsNumericUpDown.Value > 0 &&
                        IsUnreservedRequestStatus(statusComboBox.Text);
                }

                if (!valid)
                {
                    MessageBox.Show(
                        dialog,
                        "Enter a patient and hospital name, a valid priority, and valid inventory-safe request details.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    dialog.DialogResult = DialogResult.None;
                }
            };

            dialog.AcceptButton = saveButton;
            dialog.Controls.AddRange(new Control[]
            {
                CreateDialogLabel("Patient Name", 25, 20), patientNameTextBox,
                CreateDialogLabel("Hospital", 220, 20), hospitalTextBox,
                CreateDialogLabel("Blood Type", 25, 90), bloodTypeComboBox,
                CreateDialogLabel("Units Required", 220, 90), unitsNumericUpDown,
                CreateDialogLabel("Priority", 25, 160), priorityComboBox,
                CreateDialogLabel("Status", 220, 160), statusComboBox,
                inventoryNotice,
                saveButton
            });

            return dialog;
        }

        private static Button CreateRequestSaveButton(string text, int x, int y)
        {
            Button saveButton = new()
            {
                Text = text,
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(165, 42, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Size = new Size(165, 42),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            saveButton.FlatAppearance.BorderSize = 0;
            return saveButton;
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