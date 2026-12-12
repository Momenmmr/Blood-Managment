using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class DashboardControl : UserControl
    {
        private readonly SemaphoreSlim refreshSemaphore = new(1, 1);
        private readonly BindingSource priorityRequestsBindingSource = new();

        public DashboardControl()
        {
            InitializeComponent();

            dgvPriorityRequests.AutoGenerateColumns = false;
            colName.DataPropertyName = "PatientName";
            colAge.DataPropertyName = "Hospital";
            colBloodType.DataPropertyName = "BloodType";
            colAmount.DataPropertyName = "UnitsRequired";
            colStatus.DataPropertyName = "Status";
            dgvPriorityRequests.DataSource = priorityRequestsBindingSource;
            Disposed += (_, _) => priorityRequestsBindingSource.Dispose();
        }

        public void UpdateLowStockAlertCount(int count)
        {
            if (!IsDisposed)
            {
                lblLowStock.Text = count.ToString();
            }
        }

        public async Task RefreshDashboardAsync()
        {
            await refreshSemaphore.WaitAsync();

            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    await con.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Donors", con))
                    {
                        lblTotalDonors.Text =
                            (await cmd.ExecuteScalarAsync())?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT SUM(AvailableUnits) FROM Inventory", con))
                    {
                        object? result = await cmd.ExecuteScalarAsync();
                        lblTotalUnits.Text =
                            result == DBNull.Value ? "0" : result?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM BloodRequests", con))
                    {
                        lblRequests.Text =
                            (await cmd.ExecuteScalarAsync())?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Inventory WHERE AvailableUnits < 10", con))
                    {
                        lblLowStock.Text =
                            (await cmd.ExecuteScalarAsync())?.ToString() ?? "0";
                    }

                    DataTable dt = new DataTable();

                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT PatientName, Hospital, BloodType,
                                 UnitsRequired, Status
                          FROM BloodRequests
                          WHERE Priority = @Priority", con))
                    {
                        cmd.Parameters.AddWithValue("@Priority", "Urgent");
                        dt.Columns.Add("PatientName", typeof(string));
                        dt.Columns.Add("Hospital", typeof(string));
                        dt.Columns.Add("BloodType", typeof(string));
                        dt.Columns.Add("UnitsRequired", typeof(int));
                        dt.Columns.Add("Status", typeof(string));

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                dt.Rows.Add(
                                    reader["PatientName"],
                                    reader["Hospital"],
                                    reader["BloodType"],
                                    reader["UnitsRequired"],
                                    reader["Status"]);
                            }
                        }
                    }

                    priorityRequestsBindingSource.DataSource = dt;
                }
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
                refreshSemaphore.Release();
            }
        }

        private void dgvPriorityRequests_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void DashboardControl_Load(object sender, EventArgs e)
        {

        }
    }
}