
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class DonorsControl : UserControl
    {
        private int refreshRequestNumber;
        private readonly object refreshSync = new();
        private CancellationTokenSource? activeRefreshCts;

        public DonorsControl()
        {
            InitializeComponent();

            txtSearchDonors.TextChanged += txtSearchDonors_TextChanged;
            btnAddDonation.Click += btnAddDonation_Click;
            btnRecordDonation.Click += btnRecordDonation_Click;
            btnCancelRefresh.Click += btnCancelRefresh_Click;
            Disposed += DonorsControl_Disposed;
        }

        private void DonorsControl_Disposed(object? sender, EventArgs e)
        {
            lock (refreshSync)
            {
                activeRefreshCts?.Cancel();
            }
        }

        private void btnCancelRefresh_Click(object? sender, EventArgs e)
        {
            lock (refreshSync)
            {
                activeRefreshCts?.Cancel();
            }
        }

        private async void txtSearchDonors_TextChanged(object? sender, EventArgs e)
        {
            await RefreshDonorsAsync();
        }

        public async Task RefreshDonorsAsync()
        {
            int requestNumber = ++refreshRequestNumber;
            CancellationTokenSource refreshCts = new();

            lock (refreshSync)
            {
                activeRefreshCts?.Cancel();
                activeRefreshCts = refreshCts;
            }

            CancellationToken cancellationToken = refreshCts.Token;
            string search = txtSearchDonors.Text.Trim();
            progressBarDonors.Visible = true;
            progressBarDonors.Value = 0;
            lblDonorRefreshStatus.Visible = true;
            lblDonorRefreshStatus.Text = "Counting matching donors...";
            btnCancelRefresh.Visible = true;
            btnCancelRefresh.Enabled = true;

            IProgress<DonorRefreshProgress> progress = new Progress<DonorRefreshProgress>(report =>
            {
                if (!IsDisposed &&
                    requestNumber == refreshRequestNumber &&
                    !cancellationToken.IsCancellationRequested)
                {
                    progressBarDonors.Value = Math.Clamp(report.Percent, 0, 99);
                    lblDonorRefreshStatus.Text = report.Status;
                }
            });

            try
            {
                List<object?[]> donorRecords = new();
                int totalRecords;
                string searchPattern = "%" + search + "%";

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    await con.OpenAsync(cancellationToken);

                    using (SqlCommand countCommand = new(
                        @"SELECT COUNT(*)
                          FROM Donors
                          WHERE DonorID LIKE @Search OR DonorName LIKE @Search", con))
                    {
                        countCommand.Parameters.AddWithValue("@Search", searchPattern);
                        totalRecords = Convert.ToInt32(
                            await countCommand.ExecuteScalarAsync(cancellationToken));
                    }

                    progress.Report(new DonorRefreshProgress(
                        0, "Loading donor records (0 of " + totalRecords + ")..."));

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
                        cmd.Parameters.AddWithValue("@Search", searchPattern);

                        using (SqlDataReader reader =
                            await cmd.ExecuteReaderAsync(cancellationToken))
                        {
                            while (await reader.ReadAsync(cancellationToken))
                            {
                                cancellationToken.ThrowIfCancellationRequested();
                                donorRecords.Add(new object?[]
                                {
                                    reader["DonorID"],
                                    reader["DonorName"],
                                    reader["Age"],
                                    reader["BloodType"],
                                    reader["Phone"],
                                    reader["LastDonation"]
                                });

                                int percent = totalRecords == 0
                                    ? 79
                                    : (int)Math.Min(
                                        79L,
                                        (long)donorRecords.Count * 79 / totalRecords);
                                progress.Report(new DonorRefreshProgress(
                                    percent,
                                    $"Loading donor records ({donorRecords.Count:N0} of {totalRecords:N0})..."));
                            }
                        }
                    }
                }

                cancellationToken.ThrowIfCancellationRequested();
                progress.Report(new DonorRefreshProgress(80, "Preparing donor records..."));
                int uiThreadId = Environment.CurrentManagedThreadId;
                List<object[]> donorRows = await Task.Run(
                    () => FormatDonorRows(
                        donorRecords,
                        totalRecords,
                        cancellationToken,
                        progress,
                        uiThreadId),
                    cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();
                if (IsDisposed || requestNumber != refreshRequestNumber)
                {
                    return;
                }

                List<object[]> previousRows = dgvDonors.Rows
                    .Cast<DataGridViewRow>()
                    .Where(row => !row.IsNewRow)
                    .Select(row => row.Cells.Cast<DataGridViewCell>()
                        .Select(cell => cell.Value ?? DBNull.Value)
                        .ToArray())
                    .ToList();

                try
                {
                    dgvDonors.Rows.Clear();
                    for (int index = 0; index < donorRows.Count; index++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        dgvDonors.Rows.Add(donorRows[index]);

                        if ((index + 1) % 100 == 0)
                        {
                            progress.Report(new DonorRefreshProgress(
                                99,
                                $"Displaying donors ({index + 1:N0} of {donorRows.Count:N0})..."));
                            await Task.Yield();
                        }
                    }
                }
                catch
                {
                    dgvDonors.Rows.Clear();
                    foreach (object[] previousRow in previousRows)
                    {
                        dgvDonors.Rows.Add(previousRow);
                    }

                    throw;
                }

                cancellationToken.ThrowIfCancellationRequested();
                progressBarDonors.Value = 100;
                lblDonorRefreshStatus.Text = $"Loaded {donorRows.Count:N0} donors.";
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                if (!IsDisposed && requestNumber == refreshRequestNumber)
                {
                    lblDonorRefreshStatus.Text = "Donor refresh cancelled.";
                }
            }
            catch (SqlException) when (cancellationToken.IsCancellationRequested)
            {
                if (!IsDisposed && requestNumber == refreshRequestNumber)
                {
                    lblDonorRefreshStatus.Text = "Donor refresh cancelled.";
                }
            }
            catch (SqlException ex)
            {
                if (!IsDisposed && requestNumber == refreshRequestNumber)
                {
                    MessageBox.Show(
                        this,
                        "Database error: " + ex.Message,
                        "Database Error",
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
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                bool ownsRefresh;
                lock (refreshSync)
                {
                    ownsRefresh = ReferenceEquals(activeRefreshCts, refreshCts);
                    if (ownsRefresh)
                    {
                        activeRefreshCts = null;
                    }
                }

                if (ownsRefresh && !IsDisposed)
                {
                    btnCancelRefresh.Enabled = false;
                    btnCancelRefresh.Visible = false;
                }

                refreshCts.Dispose();
            }
        }

        private static List<object[]> FormatDonorRows(
            List<object?[]> donorRecords,
            int totalRecords,
            CancellationToken cancellationToken,
            IProgress<DonorRefreshProgress> progress,
            int uiThreadId)
        {
            int workerThreadId = Environment.CurrentManagedThreadId;
            Debug.WriteLine(
                $"Donor formatting: UI thread {uiThreadId}; worker thread {workerThreadId}.");
            Debug.Assert(uiThreadId != workerThreadId);

            List<object[]> donorRows = new(donorRecords.Count);
            for (int index = 0; index < donorRecords.Count; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                object?[] donorRecord = donorRecords[index];
                string lastDonation = donorRecord[5] is null or DBNull
                    ? "N/A"
                    : Convert.ToDateTime(donorRecord[5]).ToString("yyyy-MM-dd");

                donorRows.Add(new object[]
                {
                    Convert.ToString(donorRecord[0]) ?? string.Empty,
                    Convert.ToString(donorRecord[1]) ?? string.Empty,
                    Convert.ToString(donorRecord[2]) ?? string.Empty,
                    Convert.ToString(donorRecord[3]) ?? string.Empty,
                    Convert.ToString(donorRecord[4]) ?? string.Empty,
                    lastDonation
                });

                if ((index + 1) % 100 == 0 || index == donorRecords.Count - 1)
                {
                    int percent = totalRecords == 0
                        ? 98
                        : 80 + (int)Math.Min(
                            18L,
                            (long)(index + 1) * 18 / totalRecords);
                    progress.Report(new DonorRefreshProgress(
                        percent,
                        $"Preparing donor records ({index + 1:N0} of {totalRecords:N0})..."));
                }
            }

            return donorRows;
        }

        private sealed record DonorRefreshProgress(int Percent, string Status);

        private async void btnAddDonation_Click(object? sender, EventArgs e)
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

            btnAddDonation.Enabled = false;

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    await con.OpenAsync();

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

                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                MessageBox.Show(
                    "Donor registered successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await RefreshDonorsAsync();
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
                    btnAddDonation.Enabled = true;
                }
            }
        }

        private async void btnRecordDonation_Click(object? sender, EventArgs e)
        {
            btnRecordDonation.Enabled = false;

            try
            {
                List<string> donorIds = new();

                try
                {
                    using SqlConnection connection = DatabaseConnection.GetConnection();
                    await connection.OpenAsync();

                    using SqlCommand command = new("SELECT DonorID FROM Donors", connection);
                    using SqlDataReader reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        donorIds.Add(reader["DonorID"].ToString()!);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        "Could not load donors: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                if (donorIds.Count == 0)
                {
                    MessageBox.Show(
                        this,
                        "Register a donor before recording a donation.",
                        "Donation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                using Form dialog = await CreateDonationDialogAsync(donorIds);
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
                        this,
                        "Units Donated must be a positive number.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string donorId = donorIdComboBox.Text;
                string status = statusComboBox.Text;

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    await connection.OpenAsync();
                    string bloodType;

                    using (SqlCommand command = new(
                        "SELECT BloodType FROM Donors WHERE DonorID = @DonorID", connection))
                    {
                        command.Parameters.AddWithValue("@DonorID", donorId);
                        object? result = await command.ExecuteScalarAsync();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show(
                                this,
                                "Donor was not found.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        bloodType = result.ToString()!;
                    }

                    using SqlTransaction transaction =
                        (SqlTransaction)await connection.BeginTransactionAsync();
                    try
                    {
                        const string insertQuery = @"
                            INSERT INTO Donations
                            (DonorID, BloodType, UnitsDonated, DonationDate, DonationStatus)
                            VALUES
                            (@DonorID, @BloodType, @UnitsDonated, @DonationDate, @DonationStatus)";

                        using (SqlCommand command =
                            new(insertQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@DonorID", donorId);
                            command.Parameters.AddWithValue("@BloodType", bloodType);
                            command.Parameters.AddWithValue("@UnitsDonated", units);
                            command.Parameters.AddWithValue("@DonationDate", datePicker.Value.Date);
                            command.Parameters.AddWithValue("@DonationStatus", status);
                            await command.ExecuteNonQueryAsync();
                        }

                        if (status == "Completed")
                        {
                            const string updateQuery = @"
                                UPDATE Inventory
                                SET AvailableUnits = AvailableUnits + @Units
                                WHERE BloodType = @BloodType";

                            using SqlCommand command =
                                new(updateQuery, connection, transaction);
                            command.Parameters.AddWithValue("@Units", units);
                            command.Parameters.AddWithValue("@BloodType", bloodType);
                            int rowsAffected = await command.ExecuteNonQueryAsync();

                            if (rowsAffected == 0)
                            {
                                throw new InvalidOperationException(
                                    "The blood type was not found in Inventory.");
                            }
                        }

                        await transaction.CommitAsync();
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }

                MessageBox.Show(
                    this,
                    status == "Completed"
                        ? "Donation completed and inventory updated."
                        : "Pending donation recorded.",
                    "Donation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await RefreshDonorsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Could not record donation: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnRecordDonation.Enabled = true;
                }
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

        private async Task<Form> CreateDonationDialogAsync(List<string> donorIds)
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
            int detailRequestNumber = 0;

            async Task UpdateDonorDetailsAsync()
            {
                int requestNumber = ++detailRequestNumber;
                string donorId = donorIdComboBox.Text;

                try
                {
                    using SqlConnection connection = DatabaseConnection.GetConnection();
                    await connection.OpenAsync();

                    const string query = @"
                        SELECT DonorName, BloodType
                        FROM Donors
                        WHERE DonorID = @DonorID";

                    using SqlCommand command = new(query, connection);
                    command.Parameters.AddWithValue("@DonorID", donorId);

                    using SqlDataReader reader = await command.ExecuteReaderAsync();
                    if (await reader.ReadAsync() &&
                        !dialog.IsDisposed &&
                        requestNumber == detailRequestNumber)
                    {
                        donorNameTextBox.Text = reader["DonorName"].ToString();
                        bloodTypeTextBox.Text = reader["BloodType"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    if (!dialog.IsDisposed && requestNumber == detailRequestNumber)
                    {
                        MessageBox.Show(
                            dialog,
                            "Could not load donor details: " + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }

            donorIdComboBox.SelectedIndexChanged += async (_, _) =>
                await UpdateDonorDetailsAsync();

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

            await UpdateDonorDetailsAsync();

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

        private void DonorsControl_Load(object sender, EventArgs e)
        {

        }

        private void dgvDonors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}