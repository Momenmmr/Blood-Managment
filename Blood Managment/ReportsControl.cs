
using Blood_Managment.Reports;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Blood_Managment
{
    public partial class ReportsControl : UserControl
    {
        private readonly BloodBankReportDataService reportDataService = new();
        private readonly BloodBankPdfReportService pdfReportService = new();
        private readonly System.Windows.Forms.Timer refreshTimer = new();
        private readonly SemaphoreSlim refreshSemaphore = new(1, 1);

        private BloodBankReportData? latestReportData;
        private CancellationTokenSource? activeRefreshCancellation;

        private bool isActive;
        private bool isDisposing;
        private bool refreshPending;
        private bool designPreviewCreated;

        public ReportsControl()
        {
            InitializeComponent();

            refreshTimer.Interval = 30000;
            refreshTimer.Tick += RefreshTimer_Tick;

            btnRefresh.Click += BtnRefresh_Click;
            btnExportPdf.Click += BtnExportPdf_Click;

            btnExportPdf.Enabled = false;

            Disposed += ReportsControl_Disposed;

            ShowDesignPreview();
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            ShowDesignPreview();
        }

        private void ShowDesignPreview()
        {
            if (designPreviewCreated || IsDisposed)
                return;

            designPreviewCreated = true;

            ReplaceChart(
                pbxInventoryChart,
                CreateDesignBarChart(
                    pbxInventoryChart.ClientSize,
                    Color.FromArgb(165, 42, 50)));

            ReplaceChart(
                pbxMonthlyChart,
                CreateDesignMonthlyChart(
                    pbxMonthlyChart.ClientSize));

            ReplaceChart(
                pbxDonationTypeChart,
                CreateDesignBarChart(
                    pbxDonationTypeChart.ClientSize,
                    Color.FromArgb(21, 128, 61)));

            ReplaceChart(
                pbxRequestStatusChart,
                CreateDesignDonutChart(
                    pbxRequestStatusChart.ClientSize));
        }

        public void ActivatePage()
        {
            if (IsDisposed || isDisposing || isActive)
                return;

            isActive = true;

            if (!refreshTimer.Enabled)
                refreshTimer.Start();

            refreshPending = true;
            _ = RefreshLatestAsync(true);
        }

        public Task<BloodBankReportData?> RefreshDataAsync()
        {
            return RefreshLatestAsync(true);
        }

        public void DeactivatePage()
        {
            if (!isActive)
                return;

            isActive = false;
            refreshPending = false;

            if (refreshTimer.Enabled)
                refreshTimer.Stop();

            activeRefreshCancellation?.Cancel();
        }

        private void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            if (isActive && !IsDisposed && !isDisposing)
                _ = RefreshLatestAsync(false);
        }

        private async void BtnRefresh_Click(object? sender, EventArgs e)
        {
            await RefreshLatestAsync(true);
        }

        private async void BtnExportPdf_Click(object? sender, EventArgs e)
        {
            if (latestReportData == null || IsDisposed || isDisposing)
                return;

            using SaveFileDialog dialog = new()
            {
                AddExtension = true,
                DefaultExt = "pdf",
                FileName = $"BloodBank_Report_{DateTime.Now:yyyy-MM-dd}.pdf",
                Filter = "PDF report (*.pdf)|*.pdf",
                OverwritePrompt = true,
                Title = "Export Blood Bank Report"
            };

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            BloodBankReportData report = latestReportData;

            btnExportPdf.Enabled = false;
            btnRefresh.Enabled = false;
            lblLoading.Visible = true;
            lblLoading.Text = "Exporting PDF...";

            try
            {
                await pdfReportService.SaveAsync(report, dialog.FileName);

                if (!IsDisposed && !isDisposing)
                {
                    MessageBox.Show(
                        FindForm(),
                        $"The report was saved successfully to:\n{dialog.FileName}",
                        "Report Exported",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !isDisposing)
                {
                    MessageBox.Show(
                        FindForm(),
                        "The report could not be created.\n\n" + ex.Message,
                        "Report Export Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && !isDisposing)
                {
                    btnExportPdf.Enabled = latestReportData != null;
                    btnRefresh.Enabled = true;
                    lblLoading.Visible = false;
                }
            }
        }

        private async Task<BloodBankReportData?> RefreshLatestAsync(bool showLoading)
        {
            if (!isActive || IsDisposed || isDisposing)
                return null;

            if (!await refreshSemaphore.WaitAsync(0))
            {
                refreshPending = true;
                return latestReportData;
            }

            refreshPending = false;

            using CancellationTokenSource refreshCancellation = new();
            activeRefreshCancellation = refreshCancellation;

            try
            {
                if (showLoading)
                {
                    btnRefresh.Enabled = false;
                    lblLoading.Visible = true;
                    lblLoading.Text = "Loading latest report data...";
                }

                BloodBankReportData report =
                    await reportDataService.LoadLatestAsync(
                        refreshCancellation.Token);

                if (refreshCancellation.IsCancellationRequested ||
                    IsDisposed ||
                    isDisposing ||
                    !isActive)
                {
                    return null;
                }

                latestReportData = report;

                UpdateReport(report);

                lblError.Visible = false;

                lblLastUpdated.Text =
                    $"Last updated: {report.GeneratedAt:MMMM d, yyyy 'at' h:mm:ss tt}";

                btnExportPdf.Enabled = true;

                return report;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !isDisposing && isActive)
                {
                    lblError.Visible = true;
                    lblError.Text =
                        "Unable to refresh database data. The last successful report remains displayed.\n" +
                        ex.Message;
                }

                return null;
            }
            finally
            {
                if (ReferenceEquals(activeRefreshCancellation, refreshCancellation))
                    activeRefreshCancellation = null;

                refreshSemaphore.Release();

                if (!IsDisposed && !isDisposing)
                {
                    btnRefresh.Enabled = true;

                    if (showLoading)
                        lblLoading.Visible = false;
                }

                if (isActive &&
                    refreshPending &&
                    !IsDisposed &&
                    !isDisposing)
                {
                    refreshPending = false;
                    _ = RefreshLatestAsync(true);
                }
            }
        }

        private void UpdateReport(BloodBankReportData report)
        {
            lblAvailableUnitsValue.Text =
                report.AvailableUnits.ToString("N0");

            lblCompletedDonationsValue.Text =
                report.TotalCompletedDonations.ToString("N0");

            lblTotalRequestsValue.Text =
                report.TotalRequests.ToString("N0");

            lblApprovedRequestsValue.Text =
                report.ApprovedRequests.ToString("N0");

            ReplaceChart(
                pbxInventoryChart,
                ReportChartRenderer.CreateHorizontalBarChart(
                    "Available units by blood type",
                    report.InventoryByBloodType,
                    Color.FromArgb(116, 27, 37),
                    "Available units"));

            ReplaceChart(
                pbxMonthlyChart,
                ReportChartRenderer.CreateMonthlyBarChart(
                    report.MonthlyDonations));

            ReplaceChart(
                pbxDonationTypeChart,
                ReportChartRenderer.CreateHorizontalBarChart(
                    "Completed donation records",
                    report.DonationsByBloodType,
                    Color.FromArgb(21, 128, 61),
                    "Completed donations"));

            ReplaceChart(
                pbxRequestStatusChart,
                ReportChartRenderer.CreateRequestStatusDonutChart(report));
        }

        private static void ReplaceChart(PictureBox pictureBox, byte[] png)
        {
            using MemoryStream stream = new(png, false);
            using Bitmap renderedImage = new(stream);

            Bitmap retainedImage = new(renderedImage);

            Image? previousImage = pictureBox.Image;
            pictureBox.Image = retainedImage;

            previousImage?.Dispose();
        }

        private static byte[] CreateDesignBarChart(Size size, Color barColor)
        {
            int width = Math.Max(400, size.Width);
            int height = Math.Max(180, size.Height);

            using Bitmap bitmap = new(width, height);
            using Graphics g = Graphics.FromImage(bitmap);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            using Font labelFont = new("Segoe UI", 10F);
            using Font valueFont = new("Segoe UI", 9F, FontStyle.Bold);
            using SolidBrush textBrush = new(Color.FromArgb(75, 85, 99));
            using SolidBrush barBrush = new(barColor);
            using SolidBrush trackBrush = new(Color.FromArgb(240, 240, 240));
            using Pen gridPen = new(Color.FromArgb(225, 225, 225));

            string[] labels =
            {
                "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"
            };

            int left = 65;
            int right = 55;
            int top = 15;
            int bottom = 15;

            int chartWidth = width - left - right;
            int chartHeight = height - top - bottom;

            if (chartWidth <= 0 || chartHeight <= 0)
                return ToPng(bitmap);

            int rowHeight = chartHeight / labels.Length;
            int barHeight = Math.Max(5, Math.Min(17, rowHeight - 6));

            for (int i = 0; i <= 4; i++)
            {
                int x = left + chartWidth * i / 4;
                g.DrawLine(gridPen, x, top, x, top + chartHeight);
            }

            for (int i = 0; i < labels.Length; i++)
            {
                int y = top + i * rowHeight;

                g.DrawString(labels[i], labelFont, textBrush, 12, y + 1);

                int barWidth = chartWidth * (i + 2) / 10;

                g.FillRectangle(
                    trackBrush,
                    left,
                    y + 3,
                    chartWidth,
                    barHeight);

                g.FillRectangle(
                    barBrush,
                    left,
                    y + 3,
                    barWidth,
                    barHeight);

                g.DrawString(
                    (i + 2).ToString(),
                    valueFont,
                    textBrush,
                    left + chartWidth + 5,
                    y + 1);
            }

            return ToPng(bitmap);
        }

        private static byte[] CreateDesignMonthlyChart(Size size)
        {
            int width = Math.Max(400, size.Width);
            int height = Math.Max(180, size.Height);

            using Bitmap bitmap = new(width, height);
            using Graphics g = Graphics.FromImage(bitmap);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            using Font labelFont = new("Segoe UI", 9F);
            using Font valueFont = new("Segoe UI", 8F, FontStyle.Bold);
            using SolidBrush textBrush = new(Color.FromArgb(75, 85, 99));
            using SolidBrush barBrush = new(Color.FromArgb(165, 42, 50));
            using Pen gridPen = new(Color.FromArgb(225, 225, 225));

            string[] months =
            {
                "Jan", "Feb", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
            };

            int left = 45;
            int right = 20;
            int top = 20;
            int bottom = 35;

            int chartWidth = width - left - right;
            int chartHeight = height - top - bottom;

            if (chartWidth <= 0 || chartHeight <= 0)
                return ToPng(bitmap);

            for (int i = 0; i <= 4; i++)
            {
                int y = top + chartHeight - chartHeight * i / 4;
                g.DrawLine(gridPen, left, y, left + chartWidth, y);
            }

            float slotWidth = (float)chartWidth / months.Length;
            float barWidth = slotWidth * 0.55F;

            for (int i = 0; i < months.Length; i++)
            {
                int value = (i * 7 + 12) % 35 + 5;
                float barHeight = chartHeight * value / 40F;

                float x = left + i * slotWidth + (slotWidth - barWidth) / 2;
                float y = top + chartHeight - barHeight;

                g.FillRectangle(barBrush, x, y, barWidth, barHeight);

                g.DrawString(
                    value.ToString(),
                    valueFont,
                    textBrush,
                    x,
                    Math.Max(top, y - 18));

                g.DrawString(
                    months[i],
                    labelFont,
                    textBrush,
                    left + i * slotWidth + 2,
                    top + chartHeight + 8);
            }

            return ToPng(bitmap);
        }

        private static byte[] CreateDesignDonutChart(Size size)
        {
            int width = Math.Max(400, size.Width);
            int height = Math.Max(180, size.Height);

            using Bitmap bitmap = new(width, height);
            using Graphics g = Graphics.FromImage(bitmap);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int diameter = Math.Min(220, Math.Min(height - 30, width / 2));

            if (diameter <= 20)
                return ToPng(bitmap);

            Rectangle circle = new(
                35,
                (height - diameter) / 2,
                diameter,
                diameter);

            using SolidBrush approved = new(Color.FromArgb(21, 128, 61));
            using SolidBrush pending = new(Color.FromArgb(234, 179, 8));
            using SolidBrush declined = new(Color.FromArgb(220, 38, 38));
            using SolidBrush hole = new(Color.White);

            g.FillPie(approved, circle, -90, 180);
            g.FillPie(pending, circle, 90, 108);
            g.FillPie(declined, circle, 198, 72);

            int holeSize = diameter / 2;

            g.FillEllipse(
                hole,
                circle.X + (diameter - holeSize) / 2,
                circle.Y + (diameter - holeSize) / 2,
                holeSize,
                holeSize);

            using Font centerFont = new("Segoe UI", 16F, FontStyle.Bold);
            using Font legendFont = new("Segoe UI", 11F);
            using SolidBrush textBrush = new(Color.FromArgb(55, 65, 81));

            using StringFormat centerFormat = new()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            g.DrawString("100", centerFont, textBrush, circle, centerFormat);

            string[] labels =
            {
                "Approved",
                "Pending",
                "Declined / Rejected"
            };

            Color[] colors =
            {
                Color.FromArgb(21, 128, 61),
                Color.FromArgb(234, 179, 8),
                Color.FromArgb(220, 38, 38)
            };

            int legendX = circle.Right + 35;
            int legendY = Math.Max(20, height / 2 - 45);

            for (int i = 0; i < labels.Length; i++)
            {
                int y = legendY + i * 35;

                using SolidBrush brush = new(colors[i]);

                g.FillRectangle(brush, legendX, y + 2, 16, 16);
                g.DrawString(labels[i], legendFont, textBrush, legendX + 25, y);
            }

            return ToPng(bitmap);
        }

        private static byte[] ToPng(Bitmap bitmap)
        {
            using MemoryStream stream = new();
            bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            return stream.ToArray();
        }

        private void pbxRequestStatusChart_Click(object? sender, EventArgs e)
        {
        }

        private void lblError_Click(object? sender, EventArgs e)
        {
        }

        private void scrollReports_Paint(object? sender, PaintEventArgs e)
        {
        }

        private void ReportsControl_Disposed(object? sender, EventArgs e)
        {
            isDisposing = true;
            isActive = false;
            refreshPending = false;

            refreshTimer.Stop();
            refreshTimer.Tick -= RefreshTimer_Tick;
            refreshTimer.Dispose();

            activeRefreshCancellation?.Cancel();

            pbxInventoryChart.Image?.Dispose();
            pbxMonthlyChart.Image?.Dispose();
            pbxDonationTypeChart.Image?.Dispose();
            pbxRequestStatusChart.Image?.Dispose();
        }
    }
}
