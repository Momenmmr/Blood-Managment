using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Blood_Managment
{
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
            SharedData.DataChanged += SharedData_DataChanged;
            InventoryManager.InventoryChanged += InventoryManager_InventoryChanged;
            Disposed += DashboardControl_Disposed;
            RefreshDashboard();
        }

        private void DashboardControl_Disposed(object? sender, EventArgs e)
        {
            SharedData.DataChanged -= SharedData_DataChanged;
            InventoryManager.InventoryChanged -= InventoryManager_InventoryChanged;
        }

        private void DashboardControl_Load(object? sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void SharedData_DataChanged(object? sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void InventoryManager_InventoryChanged(object? sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            IReadOnlyList<InventoryStock> stocks = InventoryManager.GetAllStocks();
            lblTotalUnits.Text = stocks.Sum(stock => stock.TotalUnits).ToString();
            lblRequests.Text = SharedData.Requests.Count.ToString();
            lblLowStock.Text = stocks.Count(stock => stock.Status is "Low Stock" or "Critical").ToString();
            lblTotalDonors.Text = SharedData.Donors.Count.ToString();

            dgvPriorityRequests.Rows.Clear();
            foreach (RequestItem request in SharedData.Requests.Where(request => request.Priority == "Urgent"))
            {
                dgvPriorityRequests.Rows.Add(request.PatientName, "-", request.BloodType, request.UnitsRequired, request.Status);
            }
        }

    }
}
