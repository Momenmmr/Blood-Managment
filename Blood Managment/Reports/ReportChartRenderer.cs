using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace Blood_Managment.Reports;

internal static class ReportChartRenderer
{
    private static readonly Color TextColor = Color.FromArgb(37, 37, 37);
    private static readonly Color SecondaryColor = Color.FromArgb(100, 100, 100);
    private static readonly Color GridColor = Color.FromArgb(228, 230, 233);
    private static readonly Color BurgundyColor = Color.FromArgb(116, 27, 37);

    public static byte[] CreateHorizontalBarChart(
        string title,
        IReadOnlyList<BloodTypeReportValue> values,
        Color accent,
        string valueLabel,
        bool statusColors = false)
    {
        const int width = 1100;
        const int height = 560;

        using Bitmap bitmap = new(width, height);
        using Graphics graphics = Graphics.FromImage(bitmap);

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        graphics.Clear(Color.White);

        using Font titleFont = new("Segoe UI", 17, FontStyle.Bold);
        using Font labelFont = new("Segoe UI", 12, FontStyle.Regular);
        using Font valueFont = new("Segoe UI", 11, FontStyle.Bold);

        using SolidBrush textBrush = new(TextColor);
        using SolidBrush secondaryBrush = new(SecondaryColor);
        using SolidBrush trackBrush = new(Color.FromArgb(244, 245, 247));

        using Pen gridPen = new(GridColor, 1);
        using StringFormat centerFormat = CenterFormat();

        graphics.DrawString(title, titleFont, textBrush, 28, 20);

        int chartTop = 90;
        int rowHeight = Math.Max(
            18,
            Math.Min(52, 420 / Math.Max(1, values.Count)));

        int labelWidth = 160;
        int barStart = 190;
        int barWidth = 770;

        long maxValue = Math.Max(
            1,
            values.Select(value => value.Value).DefaultIfEmpty(0).Max());

        for (int tick = 0; tick <= 4; tick++)
        {
            int x = barStart + barWidth * tick / 4;

            graphics.DrawLine(
                gridPen,
                x,
                chartTop - 8,
                x,
                chartTop + rowHeight * Math.Max(values.Count, 1));

            string tickText = (maxValue * tick / 4).ToString("N0");

            SizeF tickSize = graphics.MeasureString(tickText, labelFont);

            graphics.DrawString(
                tickText,
                labelFont,
                secondaryBrush,
                x - tickSize.Width / 2,
                chartTop + rowHeight * Math.Max(values.Count, 1) + 10);
        }

        for (int index = 0; index < values.Count; index++)
        {
            BloodTypeReportValue item = values[index];

            int y = chartTop + index * rowHeight;
            int barHeight = Math.Max(4, Math.Min(28, rowHeight - 12));
            int barY = y + (rowHeight - barHeight) / 2;

            graphics.DrawString(
                item.BloodType,
                labelFont,
                textBrush,
                new RectangleF(28, y, labelWidth - 16, rowHeight),
                centerFormat);

            graphics.FillRectangle(
                trackBrush,
                barStart,
                barY,
                barWidth,
                barHeight);

            int filledWidth = (int)Math.Round(
                barWidth * (double)item.Value / maxValue);

            if (filledWidth > 0)
            {
                using SolidBrush barBrush = new(
                    statusColors ? StatusColor(item.BloodType) : accent);

                graphics.FillRectangle(
                    barBrush,
                    barStart,
                    barY,
                    filledWidth,
                    barHeight);
            }

            graphics.DrawString(
                item.Value.ToString("N0"),
                valueFont,
                textBrush,
                new RectangleF(barStart + barWidth + 18, y, 100, rowHeight),
                centerFormat);
        }

        graphics.DrawString(
            valueLabel,
            labelFont,
            secondaryBrush,
            barStart,
            height - 34);

        return ToPng(bitmap);
    }

    public static byte[] CreateMonthlyBarChart(
        IReadOnlyList<MonthlyDonationReportValue> values)
    {
        const int width = 1100;
        const int height = 560;

        using Bitmap bitmap = new(width, height);
        using Graphics graphics = Graphics.FromImage(bitmap);

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        graphics.Clear(Color.White);

        using Font titleFont = new("Segoe UI", 17, FontStyle.Bold);
        using Font axisFont = new("Segoe UI", 10, FontStyle.Regular);
        using Font valueFont = new("Segoe UI", 9, FontStyle.Bold);

        using SolidBrush textBrush = new(TextColor);
        using SolidBrush secondaryBrush = new(SecondaryColor);
        using SolidBrush barBrush = new(BurgundyColor);

        using Pen gridPen = new(GridColor, 1);

        graphics.DrawString(
            "Completed donation records",
            titleFont,
            textBrush,
            28,
            20);

        const int left = 78;
        const int top = 88;
        const int plotWidth = 960;
        const int plotHeight = 365;

        long maxValue = Math.Max(
            1,
            values.Select(value => value.DonationCount).DefaultIfEmpty(0).Max());

        for (int tick = 0; tick <= 4; tick++)
        {
            int y = top + plotHeight - plotHeight * tick / 4;

            graphics.DrawLine(
                gridPen,
                left,
                y,
                left + plotWidth,
                y);

            string tickText = (maxValue * tick / 4).ToString("N0");

            SizeF tickSize = graphics.MeasureString(tickText, axisFont);

            graphics.DrawString(
                tickText,
                axisFont,
                secondaryBrush,
                left - tickSize.Width - 12,
                y - tickSize.Height / 2);
        }

        if (values.Count > 0)
        {
            float slotWidth = (float)plotWidth / values.Count;
            float barWidth = slotWidth * 0.56F;

            using StringFormat monthFormat = new()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter
            };

            for (int index = 0; index < values.Count; index++)
            {
                MonthlyDonationReportValue item = values[index];

                float barHeight = (float)(
                    plotHeight * item.DonationCount / maxValue);

                float x = left + index * slotWidth + (slotWidth - barWidth) / 2;
                float y = top + plotHeight - barHeight;

                if (item.DonationCount > 0)
                {
                    graphics.FillRectangle(
                        barBrush,
                        x,
                        y,
                        barWidth,
                        barHeight);
                }

                string value = item.DonationCount.ToString("N0");

                SizeF valueSize = graphics.MeasureString(value, valueFont);

                graphics.DrawString(
                    value,
                    valueFont,
                    textBrush,
                    x + (barWidth - valueSize.Width) / 2,
                    Math.Max(top - 3, y - valueSize.Height - 3));

                string month = item.Month.ToString("MMM yy");

                graphics.DrawString(
                    month,
                    axisFont,
                    secondaryBrush,
                    new RectangleF(
                        left + index * slotWidth,
                        top + plotHeight + 10,
                        slotWidth,
                        30),
                    monthFormat);
            }
        }

        return ToPng(bitmap);
    }

    public static byte[] CreateRequestStatusDonutChart(
        BloodBankReportData report)
    {
        const int width = 1100;
        const int height = 600;

        using Bitmap bitmap = new(width, height);
        using Graphics graphics = Graphics.FromImage(bitmap);

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        graphics.Clear(Color.White);

        using Font titleFont = new("Segoe UI", 17, FontStyle.Bold);
        using Font categoryFont = new("Segoe UI", 12, FontStyle.Regular);
        using Font legendFont = new("Segoe UI", 11, FontStyle.Bold);
        using Font centerTitleFont = new("Segoe UI", 12, FontStyle.Bold);
        using Font centerValueFont = new("Segoe UI", 28, FontStyle.Bold);

        using SolidBrush textBrush = new(TextColor);
        using SolidBrush secondaryBrush = new(SecondaryColor);

        graphics.DrawString(
            "Request Status Distribution",
            titleFont,
            textBrush,
            28,
            20);

        long approved = report.ApprovedRequests;
        long pending = report.PendingRequests;
        long declined = report.DeclinedRequests;

        long recognizedStatusCount = approved + pending + declined;

        long total = Math.Max(0, report.TotalRequests);

        long other = Math.Max(0, total - recognizedStatusCount);

        List<(string Label, long Count, Color Color)> categories = new()
        {
            ("Approved", approved, Color.FromArgb(21, 128, 61)),
            ("Pending", pending, Color.FromArgb(234, 179, 8)),
            ("Declined / Rejected", declined, Color.FromArgb(220, 38, 38))
        };

        if (other > 0)
        {
            categories.Add(
                ("Other Statuses", other, Color.FromArgb(100, 116, 139)));
        }

        RectangleF ringBounds = new(90, 90, 420, 420);

        if (total == 0)
        {
            using SolidBrush neutralBrush = new(
                Color.FromArgb(226, 232, 240));

            using SolidBrush holeBrush = new(Color.White);

            graphics.FillEllipse(neutralBrush, ringBounds);

            graphics.FillEllipse(
                holeBrush,
                new RectangleF(205, 205, 190, 190));
        }
        else
        {
            float startAngle = -90;

            foreach ((string label, long count, Color segmentColor) in categories)
            {
                if (count <= 0)
                    continue;

                float sweepAngle = (float)(count * 360D / total);

                using SolidBrush segmentBrush = new(segmentColor);

                graphics.FillPie(
                    segmentBrush,
                    ringBounds,
                    startAngle,
                    sweepAngle);

                startAngle += sweepAngle;
            }

            using SolidBrush holeBrush = new(Color.White);

            graphics.FillEllipse(
                holeBrush,
                new RectangleF(205, 205, 190, 190));
        }

        using StringFormat centerFormat = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        graphics.DrawString(
            "TOTAL REQUESTS",
            centerTitleFont,
            secondaryBrush,
            new RectangleF(205, 255, 190, 38),
            centerFormat);

        graphics.DrawString(
            total.ToString("N0"),
            centerValueFont,
            textBrush,
            new RectangleF(205, 293, 190, 52),
            centerFormat);

        int legendX = 590;
        int legendY = 128;

        for (int index = 0; index < categories.Count; index++)
        {
            (string label, long count, Color segmentColor) = categories[index];

            double percentage = total == 0
                ? 0
                : count * 100D / total;

            using SolidBrush swatchBrush = new(segmentColor);

            graphics.FillRectangle(
                swatchBrush,
                legendX,
                legendY + index * 82,
                22,
                22);

            graphics.DrawString(
                label,
                legendFont,
                textBrush,
                new RectangleF(
                    legendX + 36,
                    legendY + index * 82 - 2,
                    390,
                    26));

            graphics.DrawString(
                $"{count:N0}  |  {percentage:0.0}%",
                categoryFont,
                secondaryBrush,
                new RectangleF(
                    legendX + 36,
                    legendY + index * 82 + 25,
                    390,
                    28));
        }

        if (total == 0)
        {
            graphics.DrawString(
                "No blood requests have been recorded.",
                categoryFont,
                secondaryBrush,
                new RectangleF(590, 470, 430, 32));
        }

        return ToPng(bitmap);
    }

    private static StringFormat CenterFormat()
    {
        return new StringFormat
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter
        };
    }

    private static Color StatusColor(string status)
    {
        if (string.Equals(
            status,
            "Approved",
            StringComparison.OrdinalIgnoreCase))
        {
            return Color.FromArgb(21, 128, 61);
        }

        if (string.Equals(
            status,
            "Pending",
            StringComparison.OrdinalIgnoreCase))
        {
            return Color.FromArgb(195, 139, 20);
        }

        if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(status, "Declined", StringComparison.OrdinalIgnoreCase))
        {
            return Color.FromArgb(165, 42, 50);
        }

        return Color.FromArgb(24, 48, 71);
    }

    private static byte[] ToPng(Bitmap bitmap)
    {
        using MemoryStream stream = new();

        bitmap.Save(stream, ImageFormat.Png);

        return stream.ToArray();
    }
}