
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Blood_Managment
{
    public partial class InventoryControl : UserControl
    {
        private const int LowStockThreshold = 10;
        private static readonly TimeSpan LowStockMonitorInterval = TimeSpan.FromSeconds(30);
        private readonly object lowStockSync = new();
        private readonly HashSet<string> monitoredLowStockTypes =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly AutoResetEvent stopLowStockMonitor = new(false);
        private Thread? lowStockMonitorThread;
        private bool lowStockMonitorStopRequested;

        private int refreshRequestNumber;
        private readonly BindingSource inventoryBindingSource = new();

        public event EventHandler<LowStockCountChangedEventArgs>? LowStockCountChanged;
        public event EventHandler<LowStockMonitorErrorEventArgs>? LowStockMonitorError;

        public InventoryControl()
        {
            InitializeComponent();

            dgvInventory.AutoGenerateColumns = false;
            colBloodType.DataPropertyName = "BloodType";
            colAvailableUnits.DataPropertyName = "AvailableUnits";
            colReservedUnits.DataPropertyName = "ReservedUnits";
            colTotalUnits.DataPropertyName = "TotalUnits";
            colStatus.DataPropertyName = "Status";
            dgvInventory.DataSource = inventoryBindingSource;
            Disposed += (_, _) => inventoryBindingSource.Dispose();

            txtSearchInventory.TextChanged += txtSearchInventory_TextChanged;
        }

        public Task RefreshInventoryAsync()
        {
            return RefreshInventoryRowsAsync(txtSearchInventory.Text);
        }

        public void StartLowStockMonitor()
        {
            _ = Handle;

            lock (lowStockSync)
            {
                if (lowStockMonitorThread != null || lowStockMonitorStopRequested)
                {
                    return;
                }

                lowStockMonitorThread = new Thread(MonitorLowStockInventory)
                {
                    IsBackground = true,
                    Name = "Blood bank low-stock monitor"
                };
                lowStockMonitorThread.Start();
            }
        }

        public void StopLowStockMonitor()
        {
            Thread? monitorThread;

            lock (lowStockSync)
            {
                if (lowStockMonitorStopRequested)
                {
                    return;
                }

                lowStockMonitorStopRequested = true;
                monitorThread = lowStockMonitorThread;
            }

            stopLowStockMonitor.Set();

            if (monitorThread != null && monitorThread != Thread.CurrentThread)
            {
                monitorThread.Join();
            }

            stopLowStockMonitor.Dispose();
        }

        private void MonitorLowStockInventory()
        {
            bool errorReported = false;

            while (!stopLowStockMonitor.WaitOne(0))
            {
                try
                {
                    HashSet<string> currentLowStockTypes = ReadLowStockTypes();
                    bool changed;

                    lock (lowStockSync)
                    {
                        changed = !monitoredLowStockTypes.SetEquals(currentLowStockTypes);
                        monitoredLowStockTypes.Clear();
                        monitoredLowStockTypes.UnionWith(currentLowStockTypes);
                    }

                    if (changed)
                    {
                        PostLowStockCountChanged();
                    }

                    errorReported = false;
                }
                catch (SqlException ex)
                {
                    ReportMonitorError(ex, ref errorReported);
                }
                catch (Exception ex)
                {
                    ReportMonitorError(ex, ref errorReported);
                }

                if (stopLowStockMonitor.WaitOne(LowStockMonitorInterval))
                {
                    break;
                }
            }
        }

        private static HashSet<string> ReadLowStockTypes()
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            SqlConnectionStringBuilder connectionString =
                new(connection.ConnectionString) { ConnectTimeout = 5 };
            connection.ConnectionString = connectionString.ConnectionString;
            connection.Open();

            using SqlCommand command = new(
                "SELECT BloodType FROM Inventory WHERE AvailableUnits < @Threshold",
                connection)
            {
                CommandTimeout = 5
            };
            command.Parameters.AddWithValue("@Threshold", LowStockThreshold);

            using SqlDataReader reader = command.ExecuteReader();
            HashSet<string> lowStockTypes = new(StringComparer.OrdinalIgnoreCase);
            while (reader.Read())
            {
                lowStockTypes.Add(reader["BloodType"].ToString() ?? string.Empty);
            }

            return lowStockTypes;
        }

        private void PostLowStockCountChanged()
        {
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed || Disposing)
                    {
                        return;
                    }

                    int count;
                    lock (lowStockSync)
                    {
                        count = monitoredLowStockTypes.Count;
                    }

                    lblLowStockTypesValue.Text = count.ToString();
                    LowStockCountChanged?.Invoke(
                        this, new LowStockCountChangedEventArgs(count));
                }));
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine("Could not post low-stock UI update: " + ex.Message);
            }
        }

        private void ReportMonitorError(Exception exception, ref bool errorReported)
        {
            Debug.WriteLine("Low-stock monitor error: " + exception);
            if (errorReported)
            {
                return;
            }

            errorReported = true;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (!IsDisposed && !Disposing)
                    {
                        LowStockMonitorError?.Invoke(
                            this, new LowStockMonitorErrorEventArgs(exception));
                    }
                }));
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine("Could not post low-stock monitor error: " + ex.Message);
            }
        }

        private async void txtSearchInventory_TextChanged(object? sender, EventArgs e)
        {
            await RefreshInventoryRowsAsync(txtSearchInventory.Text);
        }

        private async Task RefreshInventoryRowsAsync(string searchText = "")
        {
            int requestNumber = ++refreshRequestNumber;

            try
            {
                List<object[]> inventoryRows = new();
                int totalUnits = 0;
                int availableUnits = 0;
                int reservedUnits = 0;
                int lowStockTypes = 0;

                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    await con.OpenAsync();

                    const string query =
                        "SELECT BloodType, AvailableUnits, ReservedUnits FROM Inventory";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string bloodType = reader["BloodType"].ToString() ?? string.Empty;
                            int available = Convert.ToInt32(reader["AvailableUnits"]);
                            int reserved = Convert.ToInt32(reader["ReservedUnits"]);
                            int total = available + reserved;

                            string status;
                            if (available <= 0)
                            {
                                status = "Critical";
                            }
                            else if (available < LowStockThreshold)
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
                                !bloodType.Contains(
                                    searchText.Trim(),
                                    StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }

                            inventoryRows.Add(new object[]
                            {
                                bloodType,
                                available,
                                reserved,
                                total,
                                status
                            });
                        }
                    }
                }

                if (IsDisposed || requestNumber != refreshRequestNumber)
                {
                    return;
                }

                DataTable inventoryTable = new();
                inventoryTable.Columns.Add("BloodType", typeof(string));
                inventoryTable.Columns.Add("AvailableUnits", typeof(int));
                inventoryTable.Columns.Add("ReservedUnits", typeof(int));
                inventoryTable.Columns.Add("TotalUnits", typeof(int));
                inventoryTable.Columns.Add("Status", typeof(string));
                foreach (object[] inventoryRow in inventoryRows)
                {
                    inventoryTable.Rows.Add(inventoryRow);
                }

                inventoryBindingSource.DataSource = inventoryTable;
                lblTotalUnitsValue.Text = totalUnits.ToString();
                lblAvailableUnitsValue.Text = availableUnits.ToString();
                lblReservedUnitsValue.Text = reservedUnits.ToString();
                lblLowStockTypesValue.Text = lowStockTypes.ToString();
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
        }

        public sealed class LowStockCountChangedEventArgs : EventArgs
        {
            public LowStockCountChangedEventArgs(int count)
            {
                Count = count;
            }

            public int Count { get; }
        }

        public sealed class LowStockMonitorErrorEventArgs : EventArgs
        {
            public LowStockMonitorErrorEventArgs(Exception exception)
            {
                Exception = exception;
            }

            public Exception Exception { get; }
        }

        private void InventoryControl_Load(object sender, EventArgs e)
        {

        }
    }
}