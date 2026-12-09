using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Blood_Managment.Reports;

public sealed class BloodBankPdfReportService
{
    public Task SaveAsync(
        BloodBankReportData report,
        string outputPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        return Task.Run(() => Save(report, outputPath, cancellationToken), cancellationToken);
    }

    private static void Save(
        BloodBankReportData report,
        string outputPath,
        CancellationToken cancellationToken)
    {
        using PdfDocument document = new();
        List<PdfPage> pages = new();

        DrawCoverPage(document, pages, report);
        DrawInventoryPage(document, pages, report);
        DrawDonationTypePage(document, pages, report);
        DrawMonthlyDonationPage(document, pages, report);
        DrawRequestPage(document, pages, report);

        for (int index = 0; index < pages.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            DrawFooter(pages[index], index + 1, pages.Count);
        }

        cancellationToken.ThrowIfCancellationRequested();
        document.Save(outputPath);
    }

    private static void DrawCoverPage(
        PdfDocument document,
        ICollection<PdfPage> pages,
        BloodBankReportData report)
    {
        PdfPage page = AddPage(document, pages);
        using XGraphics graphics = XGraphics.FromPdfPage(page);

        graphics.DrawRectangle(new XSolidBrush(Colors.Burgundy), 0, 0, page.Width.Point, 218);
        graphics.DrawString("BLOOD BANK MANAGEMENT SYSTEM", Font(12, true), XBrushes.White,
            new XRect(42, 40, 510, 22), XStringFormats.TopLeft);
        graphics.DrawString("Blood Bank Statistics &\nPerformance Report", Font(25, true), XBrushes.White,
            new XRect(42, 78, 510, 76), XStringFormats.TopLeft);
        graphics.DrawString($"Generated {report.GeneratedAt:MMMM d, yyyy  'at' h:mm tt}",
            Font(10), new XSolidBrush(Colors.PaleText), new XRect(42, 174, 510, 20), XStringFormats.TopLeft);

        DrawSectionTitle(graphics, "Key Statistics", 42, 244);
        DrawMetricCard(graphics, 42, 276, 246, 94, "Total Donors", report.TotalDonors, Colors.Burgundy);
        DrawMetricCard(graphics, 307, 276, 246, 94, "Total Donations", report.TotalCompletedDonations, Colors.Green);
        DrawMetricCard(graphics, 42, 386, 246, 94, "Available Blood Units", report.AvailableUnits, Colors.Navy);
        DrawMetricCard(graphics, 307, 386, 246, 94, "Total Blood Requests", report.TotalRequests, Colors.Red);

        DrawSectionTitle(graphics, "Current Situation", 42, 518);
        string summary =
            $"The database contains {report.TotalDonors:N0} donors and {report.TotalCompletedDonations:N0} completed donation records. " +
            $"Inventory currently lists {report.AvailableUnits:N0} available blood units across the eight standard blood types. " +
            $"There are {report.TotalRequests:N0} blood requests: {report.ApprovedRequests:N0} approved, " +
            $"{report.DeclinedRequests:N0} declined or rejected, and {report.PendingRequests:N0} pending. " +
            "Donation totals include records marked Completed; pending donations are not counted as completed.";
        DrawParagraph(graphics, summary, new XRect(42, 552, 510, 128), Font(11), new XSolidBrush(Colors.Text), 19);
        graphics.DrawString("Source: BloodBankDB", Font(9), new XSolidBrush(Colors.Secondary),
            new XRect(42, 704, 510, 18), XStringFormats.TopLeft);
    }

    private static void DrawInventoryPage(
        PdfDocument document,
        ICollection<PdfPage> pages,
        BloodBankReportData report)
    {
        PdfPage page = AddPage(document, pages);
        using XGraphics graphics = XGraphics.FromPdfPage(page);
        DrawPageHeader(graphics, "Inventory Analysis", report.GeneratedAt);
        DrawSectionTitle(graphics, "Available Units by Blood Type", 42, 112);

        byte[] chart = ReportChartRenderer.CreateHorizontalBarChart(
            "Available units", report.InventoryByBloodType, System.Drawing.Color.FromArgb(116, 27, 37), "units");
        DrawChart(graphics, chart, new XRect(42, 144, 510, 284));

        DrawSectionTitle(graphics, "Inventory Detail", 42, 452);
        DrawTable(graphics, 42, 484, 510,
            new[] { "Blood Type", "Available Units" },
            report.InventoryByBloodType.Select(row => new[] { row.BloodType, row.Value.ToString("N0") }).ToList(),
            new[] { 0.62, 0.38 });
        DrawTableTotal(graphics, 42, 484 + 30 + report.InventoryByBloodType.Count * 28,
            510, "Total Available Units", report.AvailableUnits.ToString("N0"));
    }

    private static void DrawDonationTypePage(
        PdfDocument document,
        ICollection<PdfPage> pages,
        BloodBankReportData report)
    {
        PdfPage page = AddPage(document, pages);
        using XGraphics graphics = XGraphics.FromPdfPage(page);
        DrawPageHeader(graphics, "Donation Analysis", report.GeneratedAt);
        DrawSectionTitle(graphics, "Completed Donations by Blood Type", 42, 112);

        byte[] chart = ReportChartRenderer.CreateHorizontalBarChart(
            "Completed donation records", report.DonationsByBloodType, System.Drawing.Color.FromArgb(21, 128, 61), "donations");
        DrawChart(graphics, chart, new XRect(42, 144, 510, 310));

        DrawSectionTitle(graphics, "Donation Detail", 42, 478);
        DrawTable(graphics, 42, 510, 510,
            new[] { "Blood Type", "Completed Donations" },
            report.DonationsByBloodType.Select(row => new[] { row.BloodType, row.Value.ToString("N0") }).ToList(),
            new[] { 0.55, 0.45 });
        graphics.DrawString("Only Donations records with DonationStatus = Completed are included.",
            Font(8.5), new XSolidBrush(Colors.Secondary), new XRect(42, 782, 510, 18), XStringFormats.TopLeft);
    }

    private static void DrawMonthlyDonationPage(
        PdfDocument document,
        ICollection<PdfPage> pages,
        BloodBankReportData report)
    {
        PdfPage page = AddPage(document, pages);
        using XGraphics graphics = XGraphics.FromPdfPage(page);
        DrawPageHeader(graphics, "Monthly Donation Analysis", report.GeneratedAt);
        DrawSectionTitle(graphics, "Completed Donations — Latest 12 Months", 42, 112);

        byte[] chart = ReportChartRenderer.CreateMonthlyBarChart(report.MonthlyDonations);
        DrawChart(graphics, chart, new XRect(42, 144, 510, 300));

        DrawSectionTitle(graphics, "Monthly Detail", 42, 466);
        DrawTable(graphics, 42, 498, 510,
            new[] { "Month", "Completed Donations" },
            report.MonthlyDonations.Select(row => new[] { row.Month.ToString("MMMM yyyy"), row.DonationCount.ToString("N0") }).ToList(),
            new[] { 0.62, 0.38 }, 22);
    }

    private static void DrawRequestPage(
        PdfDocument document,
        ICollection<PdfPage> pages,
        BloodBankReportData report)
    {
        PdfPage page = AddPage(document, pages);
        using XGraphics graphics = XGraphics.FromPdfPage(page);
        DrawPageHeader(graphics, "Blood Request Analysis", report.GeneratedAt);
        DrawSectionTitle(graphics, "Request Status Distribution", 42, 112);

        List<BloodTypeReportValue> chartRows = report.RequestsByStatus
            .Select(status => new BloodTypeReportValue(status.Status, status.RequestCount))
            .ToList();
        byte[] chart = ReportChartRenderer.CreateHorizontalBarChart(
            "Requests by recorded status", chartRows, System.Drawing.Color.FromArgb(116, 27, 37), "requests", statusColors: true);
        DrawChart(graphics, chart, new XRect(42, 144, 510, 280));

        DrawSectionTitle(graphics, "Recorded Status Values", 42, 454);
        List<string[]> statusRows = report.RequestsByStatus
            .Select(row => new[] { row.Status, row.RequestCount.ToString("N0") })
            .ToList();
        DrawTable(graphics, 42, 486, 510,
            new[] { "Database Status", "Requests" }, statusRows, new[] { 0.68, 0.32 });

        int tableBottom = 486 + 30 + statusRows.Count * 28;
        DrawTableTotal(graphics, 42, tableBottom, 510, "Total Blood Requests", report.TotalRequests.ToString("N0"));
        int summaryY = tableBottom + 44;
        graphics.DrawString(
            $"Approved: {report.ApprovedRequests:N0}     Declined / Rejected: {report.DeclinedRequests:N0}     Pending: {report.PendingRequests:N0}",
            Font(9, true), new XSolidBrush(Colors.Text), new XRect(42, summaryY, 510, 20), XStringFormats.TopLeft);
        graphics.DrawString("Declined totals combine the database status values Declined and Rejected.",
            Font(8.5), new XSolidBrush(Colors.Secondary), new XRect(42, summaryY + 22, 510, 18), XStringFormats.TopLeft);
    }

    private static PdfPage AddPage(PdfDocument document, ICollection<PdfPage> pages)
    {
        PdfPage page = document.AddPage();
        page.Width = XUnit.FromMillimeter(210);
        page.Height = XUnit.FromMillimeter(297);
        pages.Add(page);
        return page;
    }

    private static void DrawPageHeader(XGraphics graphics, string title, DateTime generatedAt)
    {
        graphics.DrawRectangle(new XSolidBrush(Colors.Burgundy), 0, 0, 595, 72);
        graphics.DrawString("BLOOD BANK MANAGEMENT SYSTEM", Font(9, true), XBrushes.White,
            new XRect(42, 15, 400, 16), XStringFormats.TopLeft);
        graphics.DrawString(title, Font(19, true), XBrushes.White,
            new XRect(42, 35, 430, 26), XStringFormats.TopLeft);
        graphics.DrawString(generatedAt.ToString("yyyy-MM-dd HH:mm"), Font(8),
            new XSolidBrush(Colors.PaleText), new XRect(430, 20, 122, 18), XStringFormats.TopRight);
    }

    private static void DrawSectionTitle(XGraphics graphics, string title, double x, double y)
    {
        graphics.DrawString(title, Font(14, true), new XSolidBrush(Colors.Text),
            new XRect(x, y, 510, 22), XStringFormats.TopLeft);
        graphics.DrawLine(new XPen(Colors.Burgundy, 1.5), x, y + 27, x + 510, y + 27);
    }

    private static void DrawMetricCard(
        XGraphics graphics, double x, double y, double width, double height,
        string title, long value, XColor accent)
    {
        XRect rect = new(x, y, width, height);
        graphics.DrawRoundedRectangle(new XPen(Colors.Border, 0.8),
            new XSolidBrush(Colors.White), rect, new XSize(7, 7));
        graphics.DrawRoundedRectangle(new XPen(accent, 0.2),
            new XSolidBrush(accent), new XRect(x, y, 6, height), new XSize(2, 2));
        graphics.DrawString(title, Font(10), new XSolidBrush(Colors.Secondary),
            new XRect(x + 20, y + 16, width - 32, 18), XStringFormats.TopLeft);
        graphics.DrawString(value.ToString("N0"), Font(23, true), new XSolidBrush(accent),
            new XRect(x + 20, y + 39, width - 32, 38), XStringFormats.TopLeft);
    }

    private static void DrawChart(XGraphics graphics, byte[] png, XRect bounds)
    {
        using MemoryStream stream = new(png, writable: false);
        using XImage image = XImage.FromStream(stream);
        graphics.DrawRoundedRectangle(new XPen(Colors.Border, 0.6),
            new XSolidBrush(Colors.White), bounds, new XSize(5, 5));
        graphics.DrawImage(image, bounds.X + 6, bounds.Y + 6, bounds.Width - 12, bounds.Height - 12);
    }

    private static void DrawTable(
        XGraphics graphics,
        double x,
        double y,
        double width,
        IReadOnlyList<string> headers,
        IReadOnlyList<string[]> rows,
        IReadOnlyList<double> columnWeights,
        double rowHeight = 28)
    {
        double headerHeight = 30;
        double totalWeight = columnWeights.Sum();
        graphics.DrawRectangle(new XSolidBrush(Colors.Burgundy), x, y, width, headerHeight);
        double currentX = x;
        for (int index = 0; index < headers.Count; index++)
        {
            double columnWidth = width * columnWeights[index] / totalWeight;
            graphics.DrawString(headers[index], Font(9, true), XBrushes.White,
                new XRect(currentX + 9, y + 8, columnWidth - 16, 16), XStringFormats.TopLeft);
            currentX += columnWidth;
        }

        for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            double rowY = y + headerHeight + rowIndex * rowHeight;
            XColor rowColor = rowIndex % 2 == 0 ? Colors.White : Colors.RowAlternate;
            graphics.DrawRectangle(new XSolidBrush(rowColor), x, rowY, width, rowHeight);
            graphics.DrawLine(new XPen(Colors.Border, 0.4), x, rowY + rowHeight, x + width, rowY + rowHeight);
            currentX = x;
            for (int columnIndex = 0; columnIndex < headers.Count; columnIndex++)
            {
                double columnWidth = width * columnWeights[columnIndex] / totalWeight;
                string value = columnIndex < rows[rowIndex].Length ? rows[rowIndex][columnIndex] : string.Empty;
                XStringFormat format = columnIndex == headers.Count - 1
                    ? XStringFormats.TopRight
                    : XStringFormats.TopLeft;
                double textX = format == XStringFormats.TopRight ? currentX + 4 : currentX + 9;
                double textWidth = columnWidth - 16;
                graphics.DrawString(value, Font(9), new XSolidBrush(Colors.Text),
                    new XRect(textX, rowY + 7, textWidth, rowHeight - 8), format);
                currentX += columnWidth;
            }
        }
    }

    private static void DrawTableTotal(
        XGraphics graphics, double x, double y, double width, string label, string value)
    {
        graphics.DrawLine(new XPen(Colors.Burgundy, 1.2), x, y, x + width, y);
        graphics.DrawString(label, Font(9, true), new XSolidBrush(Colors.Text),
            new XRect(x + 9, y + 7, width * 0.65, 18), XStringFormats.TopLeft);
        graphics.DrawString(value, Font(9, true), new XSolidBrush(Colors.Text),
            new XRect(x + width * 0.68, y + 7, width * 0.29, 18), XStringFormats.TopRight);
    }

    private static void DrawParagraph(
        XGraphics graphics, string text, XRect bounds, XFont font, XBrush brush, double lineHeight)
    {
        List<string> lines = WrapText(graphics, text, font, bounds.Width);
        for (int index = 0; index < lines.Count && index * lineHeight < bounds.Height; index++)
        {
            graphics.DrawString(lines[index], font, brush,
                new XRect(bounds.X, bounds.Y + index * lineHeight, bounds.Width, lineHeight), XStringFormats.TopLeft);
        }
    }

    private static List<string> WrapText(XGraphics graphics, string text, XFont font, double width)
    {
        List<string> lines = new();
        string current = string.Empty;
        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string candidate = current.Length == 0 ? word : current + " " + word;
            if (current.Length > 0 && graphics.MeasureString(candidate, font).Width > width)
            {
                lines.Add(current);
                current = word;
            }
            else
            {
                current = candidate;
            }
        }

        if (current.Length > 0)
        {
            lines.Add(current);
        }

        return lines;
    }

    private static void DrawFooter(PdfPage page, int pageNumber, int pageCount)
    {
        using XGraphics graphics = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
        graphics.DrawLine(new XPen(Colors.Border, 0.6), 42, 806, 553, 806);
        graphics.DrawString("BloodBankDB • Blood Bank Management System", Font(8),
            new XSolidBrush(Colors.Secondary), new XRect(42, 814, 380, 14), XStringFormats.TopLeft);
        graphics.DrawString($"Page {pageNumber} of {pageCount}", Font(8),
            new XSolidBrush(Colors.Secondary), new XRect(430, 814, 123, 14), XStringFormats.TopRight);
    }

    private static XFont Font(double size, bool bold = false)
    {
        return new XFont("Segoe UI", size, bold ? XFontStyleEx.Bold : XFontStyleEx.Regular);
    }

    private static class Colors
    {
        public static readonly XColor White = XColor.FromArgb(255, 255, 255);
        public static readonly XColor Burgundy = XColor.FromArgb(116, 27, 37);
        public static readonly XColor Red = XColor.FromArgb(165, 42, 50);
        public static readonly XColor Green = XColor.FromArgb(21, 128, 61);
        public static readonly XColor Navy = XColor.FromArgb(24, 48, 71);
        public static readonly XColor Text = XColor.FromArgb(37, 37, 37);
        public static readonly XColor Secondary = XColor.FromArgb(100, 100, 100);
        public static readonly XColor PaleText = XColor.FromArgb(242, 224, 225);
        public static readonly XColor Border = XColor.FromArgb(222, 222, 222);
        public static readonly XColor RowAlternate = XColor.FromArgb(247, 247, 247);
    }
}
