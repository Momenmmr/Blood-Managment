using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
            Load += DashboardControl_Load;
        }

        private void DashboardControl_Load(object? sender, EventArgs e)
        {
            RefreshDashboard();
        }

        public void RefreshDashboard()
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Donors", con))
                    {
                        lblTotalDonors.Text =
                            cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT SUM(AvailableUnits) FROM Inventory", con))
                    {
                        object? result = cmd.ExecuteScalar();
                        lblTotalUnits.Text =
                            result == DBNull.Value ? "0" : result?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM BloodRequests", con))
                    {
                        lblRequests.Text =
                            cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Inventory WHERE AvailableUnits < 10", con))
                    {
                        lblLowStock.Text =
                            cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    DataTable dt = new DataTable();

                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT PatientName, Hospital, BloodType,
                                 UnitsRequired, Status
                          FROM BloodRequests
                          WHERE Priority = @Priority", con))
                    {
                        cmd.Parameters.AddWithValue("@Priority", "Urgent");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }

                    dgvPriorityRequests.DataSource = null;
                    dgvPriorityRequests.Columns.Clear();
                    dgvPriorityRequests.AutoGenerateColumns = true;
                    dgvPriorityRequests.DataSource = dt;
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

        private void dgvPriorityRequests_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}