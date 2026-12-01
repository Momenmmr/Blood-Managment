
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class InventoryControl : UserControl
    {
        public InventoryControl()
        {
            InitializeComponent();

            txtSearchInventory.TextChanged += txtSearchInventory_TextChanged;

            RefreshInventory();
        }

        public void RefreshInventory()
        {
            RefreshInventoryRows(txtSearchInventory.Text);
        }

        private void txtSearchInventory_TextChanged(object? sender, EventArgs e)
        {
            RefreshInventoryRows(txtSearchInventory.Text);
        }

        private void RefreshInventoryRows(string searchText = "")
        {
            try
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = "SELECT BloodType, AvailableUnits, ReservedUnits FROM Inventory";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int totalUnits = 0;
                        int availableUnits = 0;
                        int reservedUnits = 0;
                        int lowStockTypes = 0;

                        dgvInventory.Rows.Clear();

                        while (reader.Read())
                        {
                            string bloodType = reader["BloodType"].ToString() ?? "";
                            int available = Convert.ToInt32(reader["AvailableUnits"]);
                            int reserved = Convert.ToInt32(reader["ReservedUnits"]);
                            int total = available + reserved;

                            string status;

                            if (available <= 0)
                            {
                                status = "Critical";
                            }
                            else if (available < 10)
                            {
                                status = "Low Stock";
                            }
                            else
                            {
                                status = "Available";
                            }

                            totalUnits += total;
                            availableUnits += available;
                            reservedUnits += reserved;

                            if (status == "Critical" || status == "Low Stock")
                            {
                                lowStockTypes++;
                            }

                            if (!string.IsNullOrWhiteSpace(searchText) &&
                                !bloodType.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }

                            dgvInventory.Rows.Add(
                                bloodType,
                                available,
                                reserved,
                                total,
                                status
                            );
                        }

                        lblTotalUnitsValue.Text = totalUnits.ToString();
                        lblAvailableUnitsValue.Text = availableUnits.ToString();
                        lblReservedUnitsValue.Text = reservedUnits.ToString();
                        lblLowStockTypesValue.Text = lowStockTypes.ToString();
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

        private void InventoryControl_Load(object sender, EventArgs e)
        {
        }
    }
}