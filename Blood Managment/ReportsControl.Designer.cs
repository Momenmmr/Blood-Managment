
using System.Drawing;
using System.Windows.Forms;

namespace Blood_Managment
{
    partial class ReportsControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            scrollReports = new Panel();
            panelFooter = new Panel();
            btnExportPdf = new Button();
            panelRequestStatus = new Panel();
            lblRequestStatusTitle = new Label();
            pbxRequestStatusChart = new PictureBox();
            panelDonationType = new Panel();
            lblDonationTypeTitle = new Label();
            pbxDonationTypeChart = new PictureBox();
            panelMonthly = new Panel();
            lblMonthlyTitle = new Label();
            pbxMonthlyChart = new PictureBox();
            panelInventory = new Panel();
            lblInventoryTitle = new Label();
            pbxInventoryChart = new PictureBox();
            tableStatistics = new TableLayoutPanel();
            cardAvailableUnits = new Panel();
            pnlAvailableUnitsAccent = new Panel();
            lblAvailableUnitsTitle = new Label();
            lblAvailableUnitsValue = new Label();
            cardCompletedDonations = new Panel();
            pnlCompletedDonationsAccent = new Panel();
            lblCompletedDonationsTitle = new Label();
            lblCompletedDonationsValue = new Label();
            cardTotalRequests = new Panel();
            pnlTotalRequestsAccent = new Panel();
            lblTotalRequestsTitle = new Label();
            lblTotalRequestsValue = new Label();
            cardApprovedRequests = new Panel();
            pnlApprovedRequestsAccent = new Panel();
            lblApprovedRequestsTitle = new Label();
            lblApprovedRequestsValue = new Label();
            lblError = new Label();
            lblLoading = new Label();
            lblLastUpdated = new Label();
            btnRefresh = new Button();
            lblSubtitle = new Label();
            lblTitle = new Label();
            scrollReports.SuspendLayout();
            panelFooter.SuspendLayout();
            panelRequestStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxRequestStatusChart).BeginInit();
            panelDonationType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxDonationTypeChart).BeginInit();
            panelMonthly.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxMonthlyChart).BeginInit();
            panelInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxInventoryChart).BeginInit();
            tableStatistics.SuspendLayout();
            cardAvailableUnits.SuspendLayout();
            cardCompletedDonations.SuspendLayout();
            cardTotalRequests.SuspendLayout();
            cardApprovedRequests.SuspendLayout();
            SuspendLayout();
            // 
            // scrollReports
            // 
            scrollReports.AutoScroll = true;
            scrollReports.AutoScrollMinSize = new Size(0, 1840);
            scrollReports.BackColor = Color.FromArgb(244, 243, 244);
            scrollReports.Controls.Add(panelFooter);
            scrollReports.Controls.Add(panelRequestStatus);
            scrollReports.Controls.Add(panelDonationType);
            scrollReports.Controls.Add(panelMonthly);
            scrollReports.Controls.Add(panelInventory);
            scrollReports.Controls.Add(tableStatistics);
            scrollReports.Controls.Add(lblError);
            scrollReports.Controls.Add(lblLoading);
            scrollReports.Controls.Add(lblLastUpdated);
            scrollReports.Controls.Add(btnRefresh);
            scrollReports.Controls.Add(lblSubtitle);
            scrollReports.Controls.Add(lblTitle);
            scrollReports.Dock = DockStyle.Fill;
            scrollReports.Location = new Point(0, 0);
            scrollReports.Name = "scrollReports";
            scrollReports.Padding = new Padding(24, 20, 24, 24);
            scrollReports.Size = new Size(972, 703);
            scrollReports.TabIndex = 0;
            scrollReports.Paint += scrollReports_Paint;
            // 
            // panelFooter
            // 
            panelFooter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelFooter.BackColor = Color.Transparent;
            panelFooter.Controls.Add(btnExportPdf);
            panelFooter.Location = new Point(24, 1762);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(891, 64);
            panelFooter.TabIndex = 0;
            // 
            // btnExportPdf
            // 
            btnExportPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportPdf.BackColor = Color.FromArgb(165, 42, 50);
            btnExportPdf.Cursor = Cursors.Hand;
            btnExportPdf.FlatAppearance.BorderSize = 0;
            btnExportPdf.FlatStyle = FlatStyle.Flat;
            btnExportPdf.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportPdf.ForeColor = Color.White;
            btnExportPdf.Location = new Point(703, 10);
            btnExportPdf.Name = "btnExportPdf";
            btnExportPdf.Size = new Size(188, 44);
            btnExportPdf.TabIndex = 2;
            btnExportPdf.Text = "Export as PDF";
            btnExportPdf.UseVisualStyleBackColor = false;
            // 
            // panelRequestStatus
            // 
            panelRequestStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelRequestStatus.BackColor = Color.White;
            panelRequestStatus.BorderStyle = BorderStyle.FixedSingle;
            panelRequestStatus.Controls.Add(lblRequestStatusTitle);
            panelRequestStatus.Controls.Add(pbxRequestStatusChart);
            panelRequestStatus.Location = new Point(24, 1356);
            panelRequestStatus.Name = "panelRequestStatus";
            panelRequestStatus.Size = new Size(891, 390);
            panelRequestStatus.TabIndex = 1;
            // 
            // lblRequestStatusTitle
            // 
            lblRequestStatusTitle.AutoSize = true;
            lblRequestStatusTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRequestStatusTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblRequestStatusTitle.Location = new Point(14, 12);
            lblRequestStatusTitle.Name = "lblRequestStatusTitle";
            lblRequestStatusTitle.Size = new Size(273, 28);
            lblRequestStatusTitle.TabIndex = 0;
            lblRequestStatusTitle.Text = "Request Status Distribution";
            // 
            // pbxRequestStatusChart
            // 
            pbxRequestStatusChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbxRequestStatusChart.BackColor = Color.White;
            pbxRequestStatusChart.Location = new Point(10, 43);
            pbxRequestStatusChart.Name = "pbxRequestStatusChart";
            pbxRequestStatusChart.Size = new Size(859, 330);
            pbxRequestStatusChart.SizeMode = PictureBoxSizeMode.Zoom;
            pbxRequestStatusChart.TabIndex = 1;
            pbxRequestStatusChart.TabStop = false;
            pbxRequestStatusChart.Click += pbxRequestStatusChart_Click;
            // 
            // panelDonationType
            // 
            panelDonationType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDonationType.BackColor = Color.White;
            panelDonationType.BorderStyle = BorderStyle.FixedSingle;
            panelDonationType.Controls.Add(lblDonationTypeTitle);
            panelDonationType.Controls.Add(pbxDonationTypeChart);
            panelDonationType.Location = new Point(24, 1022);
            panelDonationType.Name = "panelDonationType";
            panelDonationType.Size = new Size(891, 318);
            panelDonationType.TabIndex = 2;
            // 
            // lblDonationTypeTitle
            // 
            lblDonationTypeTitle.AutoSize = true;
            lblDonationTypeTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDonationTypeTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblDonationTypeTitle.Location = new Point(14, 12);
            lblDonationTypeTitle.Name = "lblDonationTypeTitle";
            lblDonationTypeTitle.Size = new Size(250, 28);
            lblDonationTypeTitle.TabIndex = 0;
            lblDonationTypeTitle.Text = "Donations by Blood Type";
            // 
            // pbxDonationTypeChart
            // 
            pbxDonationTypeChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbxDonationTypeChart.BackColor = Color.White;
            pbxDonationTypeChart.Location = new Point(14, 46);
            pbxDonationTypeChart.Name = "pbxDonationTypeChart";
            pbxDonationTypeChart.Size = new Size(859, 258);
            pbxDonationTypeChart.SizeMode = PictureBoxSizeMode.Zoom;
            pbxDonationTypeChart.TabIndex = 1;
            pbxDonationTypeChart.TabStop = false;
            // 
            // panelMonthly
            // 
            panelMonthly.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelMonthly.BackColor = Color.White;
            panelMonthly.BorderStyle = BorderStyle.FixedSingle;
            panelMonthly.Controls.Add(lblMonthlyTitle);
            panelMonthly.Controls.Add(pbxMonthlyChart);
            panelMonthly.Location = new Point(24, 646);
            panelMonthly.Name = "panelMonthly";
            panelMonthly.Size = new Size(891, 360);
            panelMonthly.TabIndex = 3;
            // 
            // lblMonthlyTitle
            // 
            lblMonthlyTitle.AutoSize = true;
            lblMonthlyTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMonthlyTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblMonthlyTitle.Location = new Point(14, 12);
            lblMonthlyTitle.Name = "lblMonthlyTitle";
            lblMonthlyTitle.Size = new Size(361, 28);
            lblMonthlyTitle.TabIndex = 0;
            lblMonthlyTitle.Text = "Monthly Donations - Last 12 Months";
            // 
            // pbxMonthlyChart
            // 
            pbxMonthlyChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbxMonthlyChart.BackColor = Color.White;
            pbxMonthlyChart.Location = new Point(14, 46);
            pbxMonthlyChart.Name = "pbxMonthlyChart";
            pbxMonthlyChart.Size = new Size(859, 300);
            pbxMonthlyChart.SizeMode = PictureBoxSizeMode.Zoom;
            pbxMonthlyChart.TabIndex = 1;
            pbxMonthlyChart.TabStop = false;
            // 
            // panelInventory
            // 
            panelInventory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelInventory.BackColor = Color.White;
            panelInventory.BorderStyle = BorderStyle.FixedSingle;
            panelInventory.Controls.Add(lblInventoryTitle);
            panelInventory.Controls.Add(pbxInventoryChart);
            panelInventory.Location = new Point(24, 312);
            panelInventory.Name = "panelInventory";
            panelInventory.Size = new Size(891, 318);
            panelInventory.TabIndex = 4;
            // 
            // lblInventoryTitle
            // 
            lblInventoryTitle.AutoSize = true;
            lblInventoryTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInventoryTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblInventoryTitle.Location = new Point(14, 12);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Size = new Size(245, 28);
            lblInventoryTitle.TabIndex = 0;
            lblInventoryTitle.Text = "Blood Inventory by Type";
            // 
            // pbxInventoryChart
            // 
            pbxInventoryChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbxInventoryChart.BackColor = Color.White;
            pbxInventoryChart.Location = new Point(14, 46);
            pbxInventoryChart.Name = "pbxInventoryChart";
            pbxInventoryChart.Size = new Size(859, 258);
            pbxInventoryChart.SizeMode = PictureBoxSizeMode.Zoom;
            pbxInventoryChart.TabIndex = 1;
            pbxInventoryChart.TabStop = false;
            // 
            // tableStatistics
            // 
            tableStatistics.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableStatistics.BackColor = Color.Transparent;
            tableStatistics.ColumnCount = 4;
            tableStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableStatistics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableStatistics.Controls.Add(cardAvailableUnits, 0, 0);
            tableStatistics.Controls.Add(cardCompletedDonations, 1, 0);
            tableStatistics.Controls.Add(cardTotalRequests, 2, 0);
            tableStatistics.Controls.Add(cardApprovedRequests, 3, 0);
            tableStatistics.Location = new Point(24, 184);
            tableStatistics.Margin = new Padding(0);
            tableStatistics.Name = "tableStatistics";
            tableStatistics.RowCount = 1;
            tableStatistics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableStatistics.Size = new Size(891, 112);
            tableStatistics.TabIndex = 5;
            // 
            // cardAvailableUnits
            // 
            cardAvailableUnits.BackColor = Color.White;
            cardAvailableUnits.BorderStyle = BorderStyle.FixedSingle;
            cardAvailableUnits.Controls.Add(pnlAvailableUnitsAccent);
            cardAvailableUnits.Controls.Add(lblAvailableUnitsTitle);
            cardAvailableUnits.Controls.Add(lblAvailableUnitsValue);
            cardAvailableUnits.Dock = DockStyle.Fill;
            cardAvailableUnits.Location = new Point(0, 0);
            cardAvailableUnits.Margin = new Padding(0, 0, 10, 0);
            cardAvailableUnits.Name = "cardAvailableUnits";
            cardAvailableUnits.Size = new Size(212, 112);
            cardAvailableUnits.TabIndex = 0;
            // 
            // pnlAvailableUnitsAccent
            // 
            pnlAvailableUnitsAccent.BackColor = Color.FromArgb(165, 42, 50);
            pnlAvailableUnitsAccent.Location = new Point(0, 0);
            pnlAvailableUnitsAccent.Name = "pnlAvailableUnitsAccent";
            pnlAvailableUnitsAccent.Size = new Size(6, 110);
            pnlAvailableUnitsAccent.TabIndex = 0;
            // 
            // lblAvailableUnitsTitle
            // 
            lblAvailableUnitsTitle.Font = new Font("Segoe UI", 9.5F);
            lblAvailableUnitsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblAvailableUnitsTitle.Location = new Point(18, 16);
            lblAvailableUnitsTitle.Name = "lblAvailableUnitsTitle";
            lblAvailableUnitsTitle.Size = new Size(185, 25);
            lblAvailableUnitsTitle.TabIndex = 1;
            lblAvailableUnitsTitle.Text = "Available Blood Units";
            // 
            // lblAvailableUnitsValue
            // 
            lblAvailableUnitsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblAvailableUnitsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblAvailableUnitsValue.Location = new Point(18, 48);
            lblAvailableUnitsValue.Name = "lblAvailableUnitsValue";
            lblAvailableUnitsValue.Size = new Size(185, 50);
            lblAvailableUnitsValue.TabIndex = 2;
            lblAvailableUnitsValue.Text = "0";
            // 
            // cardCompletedDonations
            // 
            cardCompletedDonations.BackColor = Color.White;
            cardCompletedDonations.BorderStyle = BorderStyle.FixedSingle;
            cardCompletedDonations.Controls.Add(pnlCompletedDonationsAccent);
            cardCompletedDonations.Controls.Add(lblCompletedDonationsTitle);
            cardCompletedDonations.Controls.Add(lblCompletedDonationsValue);
            cardCompletedDonations.Dock = DockStyle.Fill;
            cardCompletedDonations.Location = new Point(222, 0);
            cardCompletedDonations.Margin = new Padding(0, 0, 10, 0);
            cardCompletedDonations.Name = "cardCompletedDonations";
            cardCompletedDonations.Size = new Size(212, 112);
            cardCompletedDonations.TabIndex = 1;
            // 
            // pnlCompletedDonationsAccent
            // 
            pnlCompletedDonationsAccent.BackColor = Color.FromArgb(21, 128, 61);
            pnlCompletedDonationsAccent.Location = new Point(0, 0);
            pnlCompletedDonationsAccent.Name = "pnlCompletedDonationsAccent";
            pnlCompletedDonationsAccent.Size = new Size(6, 110);
            pnlCompletedDonationsAccent.TabIndex = 0;
            // 
            // lblCompletedDonationsTitle
            // 
            lblCompletedDonationsTitle.Font = new Font("Segoe UI", 9.5F);
            lblCompletedDonationsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCompletedDonationsTitle.Location = new Point(18, 16);
            lblCompletedDonationsTitle.Name = "lblCompletedDonationsTitle";
            lblCompletedDonationsTitle.Size = new Size(185, 25);
            lblCompletedDonationsTitle.TabIndex = 1;
            lblCompletedDonationsTitle.Text = "Completed Donations";
            // 
            // lblCompletedDonationsValue
            // 
            lblCompletedDonationsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCompletedDonationsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblCompletedDonationsValue.Location = new Point(18, 48);
            lblCompletedDonationsValue.Name = "lblCompletedDonationsValue";
            lblCompletedDonationsValue.Size = new Size(185, 50);
            lblCompletedDonationsValue.TabIndex = 2;
            lblCompletedDonationsValue.Text = "0";
            // 
            // cardTotalRequests
            // 
            cardTotalRequests.BackColor = Color.White;
            cardTotalRequests.BorderStyle = BorderStyle.FixedSingle;
            cardTotalRequests.Controls.Add(pnlTotalRequestsAccent);
            cardTotalRequests.Controls.Add(lblTotalRequestsTitle);
            cardTotalRequests.Controls.Add(lblTotalRequestsValue);
            cardTotalRequests.Dock = DockStyle.Fill;
            cardTotalRequests.Location = new Point(444, 0);
            cardTotalRequests.Margin = new Padding(0, 0, 10, 0);
            cardTotalRequests.Name = "cardTotalRequests";
            cardTotalRequests.Size = new Size(212, 112);
            cardTotalRequests.TabIndex = 2;
            // 
            // pnlTotalRequestsAccent
            // 
            pnlTotalRequestsAccent.BackColor = Color.FromArgb(37, 99, 235);
            pnlTotalRequestsAccent.Location = new Point(0, 0);
            pnlTotalRequestsAccent.Name = "pnlTotalRequestsAccent";
            pnlTotalRequestsAccent.Size = new Size(6, 110);
            pnlTotalRequestsAccent.TabIndex = 0;
            // 
            // lblTotalRequestsTitle
            // 
            lblTotalRequestsTitle.Font = new Font("Segoe UI", 9.5F);
            lblTotalRequestsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalRequestsTitle.Location = new Point(18, 16);
            lblTotalRequestsTitle.Name = "lblTotalRequestsTitle";
            lblTotalRequestsTitle.Size = new Size(185, 25);
            lblTotalRequestsTitle.TabIndex = 1;
            lblTotalRequestsTitle.Text = "Total Blood Requests";
            // 
            // lblTotalRequestsValue
            // 
            lblTotalRequestsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalRequestsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblTotalRequestsValue.Location = new Point(18, 48);
            lblTotalRequestsValue.Name = "lblTotalRequestsValue";
            lblTotalRequestsValue.Size = new Size(185, 50);
            lblTotalRequestsValue.TabIndex = 2;
            lblTotalRequestsValue.Text = "0";
            // 
            // cardApprovedRequests
            // 
            cardApprovedRequests.BackColor = Color.White;
            cardApprovedRequests.BorderStyle = BorderStyle.FixedSingle;
            cardApprovedRequests.Controls.Add(pnlApprovedRequestsAccent);
            cardApprovedRequests.Controls.Add(lblApprovedRequestsTitle);
            cardApprovedRequests.Controls.Add(lblApprovedRequestsValue);
            cardApprovedRequests.Dock = DockStyle.Fill;
            cardApprovedRequests.Location = new Point(666, 0);
            cardApprovedRequests.Margin = new Padding(0);
            cardApprovedRequests.Name = "cardApprovedRequests";
            cardApprovedRequests.Size = new Size(225, 112);
            cardApprovedRequests.TabIndex = 3;
            // 
            // pnlApprovedRequestsAccent
            // 
            pnlApprovedRequestsAccent.BackColor = Color.FromArgb(234, 179, 8);
            pnlApprovedRequestsAccent.Location = new Point(0, 0);
            pnlApprovedRequestsAccent.Name = "pnlApprovedRequestsAccent";
            pnlApprovedRequestsAccent.Size = new Size(6, 110);
            pnlApprovedRequestsAccent.TabIndex = 0;
            // 
            // lblApprovedRequestsTitle
            // 
            lblApprovedRequestsTitle.Font = new Font("Segoe UI", 9.5F);
            lblApprovedRequestsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblApprovedRequestsTitle.Location = new Point(18, 16);
            lblApprovedRequestsTitle.Name = "lblApprovedRequestsTitle";
            lblApprovedRequestsTitle.Size = new Size(185, 25);
            lblApprovedRequestsTitle.TabIndex = 1;
            lblApprovedRequestsTitle.Text = "Approved Requests";
            // 
            // lblApprovedRequestsValue
            // 
            lblApprovedRequestsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblApprovedRequestsValue.ForeColor = Color.FromArgb(37, 37, 37);
            lblApprovedRequestsValue.Location = new Point(18, 48);
            lblApprovedRequestsValue.Name = "lblApprovedRequestsValue";
            lblApprovedRequestsValue.Size = new Size(185, 50);
            lblApprovedRequestsValue.TabIndex = 2;
            lblApprovedRequestsValue.Text = "0";
            // 
            // lblError
            // 
            lblError.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblError.BackColor = Color.FromArgb(254, 242, 242);
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(153, 27, 27);
            lblError.Location = new Point(24, 124);
            lblError.Name = "lblError";
            lblError.Padding = new Padding(10);
            lblError.Size = new Size(891, 48);
            lblError.TabIndex = 6;
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.Visible = false;
            lblError.Click += lblError_Click;
            // 
            // lblLoading
            // 
            lblLoading.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLoading.AutoSize = true;
            lblLoading.BackColor = Color.FromArgb(255, 249, 230);
            lblLoading.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLoading.ForeColor = Color.FromArgb(146, 64, 14);
            lblLoading.Location = new Point(700, 66);
            lblLoading.Name = "lblLoading";
            lblLoading.Padding = new Padding(8, 4, 8, 4);
            lblLoading.Size = new Size(93, 28);
            lblLoading.TabIndex = 7;
            lblLoading.Text = "Loading...";
            lblLoading.Visible = false;
            // 
            // lblLastUpdated
            // 
            lblLastUpdated.AutoSize = true;
            lblLastUpdated.Font = new Font("Segoe UI", 8.5F);
            lblLastUpdated.ForeColor = Color.FromArgb(100, 116, 139);
            lblLastUpdated.Location = new Point(26, 100);
            lblLastUpdated.Name = "lblLastUpdated";
            lblLastUpdated.Size = new Size(165, 20);
            lblLastUpdated.TabIndex = 8;
            lblLastUpdated.Text = "Last updated: Loading...";
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(24, 48, 71);
            btnRefresh.Location = new Point(799, 24);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(116, 38);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(26, 72);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(397, 23);
            lblSubtitle.TabIndex = 9;
            lblSubtitle.Text = "Blood bank performance and operational statistics.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(37, 37, 37);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(335, 50);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "Reports & Analytics";
            // 
            // ReportsControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 244);
            Controls.Add(scrollReports);
            Name = "ReportsControl";
            Size = new Size(972, 703);
            scrollReports.ResumeLayout(false);
            scrollReports.PerformLayout();
            panelFooter.ResumeLayout(false);
            panelRequestStatus.ResumeLayout(false);
            panelRequestStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxRequestStatusChart).EndInit();
            panelDonationType.ResumeLayout(false);
            panelDonationType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxDonationTypeChart).EndInit();
            panelMonthly.ResumeLayout(false);
            panelMonthly.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxMonthlyChart).EndInit();
            panelInventory.ResumeLayout(false);
            panelInventory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxInventoryChart).EndInit();
            tableStatistics.ResumeLayout(false);
            cardAvailableUnits.ResumeLayout(false);
            cardCompletedDonations.ResumeLayout(false);
            cardTotalRequests.ResumeLayout(false);
            cardApprovedRequests.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel scrollReports;
        private Panel panelFooter;
        private Button btnExportPdf;

        private Panel panelRequestStatus;
        private PictureBox pbxRequestStatusChart;
        private Label lblRequestStatusTitle;

        private Panel panelDonationType;
        private PictureBox pbxDonationTypeChart;
        private Label lblDonationTypeTitle;

        private Panel panelMonthly;
        private PictureBox pbxMonthlyChart;
        private Label lblMonthlyTitle;

        private Panel panelInventory;
        private PictureBox pbxInventoryChart;
        private Label lblInventoryTitle;

        private TableLayoutPanel tableStatistics;

        private Panel cardAvailableUnits;
        private Panel pnlAvailableUnitsAccent;
        private Label lblAvailableUnitsTitle;
        private Label lblAvailableUnitsValue;

        private Panel cardCompletedDonations;
        private Panel pnlCompletedDonationsAccent;
        private Label lblCompletedDonationsTitle;
        private Label lblCompletedDonationsValue;

        private Panel cardTotalRequests;
        private Panel pnlTotalRequestsAccent;
        private Label lblTotalRequestsTitle;
        private Label lblTotalRequestsValue;

        private Panel cardApprovedRequests;
        private Panel pnlApprovedRequestsAccent;
        private Label lblApprovedRequestsTitle;
        private Label lblApprovedRequestsValue;

        private Label lblLastUpdated;
        private Button btnRefresh;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label lblLoading;
        private Label lblError;
    }
}
