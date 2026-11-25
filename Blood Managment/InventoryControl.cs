namespace Blood_Managment
{
    public partial class InventoryControl : UserControl
    {
        public InventoryControl()
        {
            InitializeComponent();
            InventoryManager.InventoryChanged += InventoryManager_InventoryChanged;
            Disposed += InventoryControl_Disposed;
            txtSearchInventory.TextChanged += txtSearchInventory_TextChanged;
            RefreshInventoryRows();
        }

        private void InventoryControl_Disposed(object? sender, EventArgs e)
        {
            InventoryManager.InventoryChanged -= InventoryManager_InventoryChanged;
        }

        public void RefreshFromSharedInventory()
        {
            RefreshInventoryRows(txtSearchInventory.Text);
        }

        private void InventoryManager_InventoryChanged(object? sender, EventArgs e)
        {
            if (!IsDisposed)
            {
                RefreshInventoryRows(txtSearchInventory.Text);
            }
        }

        private void txtSearchInventory_TextChanged(object? sender, EventArgs e)
        {
            RefreshInventoryRows(txtSearchInventory.Text);
        }

        private void RefreshInventoryRows(string searchText = "")
        {
            IReadOnlyList<InventoryStock> stocks = InventoryManager.GetAllStocks();
            RefreshSummaryCards(stocks);

            dgvInventory.Rows.Clear();

            foreach (InventoryStock stock in stocks)
            {
                if (!string.IsNullOrWhiteSpace(searchText) &&
                    !stock.BloodType.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                dgvInventory.Rows.Add(
                    stock.BloodType,
                    stock.AvailableUnits,
                    stock.ReservedUnits,
                    stock.TotalUnits,
                    stock.Status);
            }
        }

        private void RefreshSummaryCards(IReadOnlyList<InventoryStock> stocks)
        {
            lblTotalUnitsValue.Text = stocks.Sum(stock => stock.TotalUnits).ToString();
            lblAvailableUnitsValue.Text = stocks.Sum(stock => stock.AvailableUnits).ToString();
            lblReservedUnitsValue.Text = stocks.Sum(stock => stock.ReservedUnits).ToString();
            lblLowStockTypesValue.Text = stocks.Count(stock => stock.Status is "Low Stock" or "Critical").ToString();
        }
    }
}
