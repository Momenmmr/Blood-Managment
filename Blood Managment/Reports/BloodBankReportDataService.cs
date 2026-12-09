using System.Data;
using Microsoft.Data.SqlClient;

namespace Blood_Managment.Reports;

public sealed class BloodBankReportDataService
{
    private static readonly string[] BloodTypes =
    {
        "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"
    };

    public async Task<BloodBankReportData> LoadLatestAsync(
        CancellationToken cancellationToken = default)
    {
        DateTime generatedAt = DateTime.Now;
        DateTime currentMonth = new(generatedAt.Year, generatedAt.Month, 1);
        DateTime monthlyPeriodStart = currentMonth.AddMonths(-11);
        DateTime monthlyPeriodEnd = currentMonth.AddMonths(1);

        using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        (long donors, long donations, long availableUnits, long requests) =
            await ReadSummaryAsync(connection, cancellationToken).ConfigureAwait(false);
        List<BloodTypeReportValue> inventory =
            await ReadBloodTypeValuesAsync(connection, false, cancellationToken).ConfigureAwait(false);
        List<BloodTypeReportValue> donationsByType =
            await ReadBloodTypeValuesAsync(connection, true, cancellationToken).ConfigureAwait(false);
        List<MonthlyDonationReportValue> monthlyDonations =
            await ReadMonthlyDonationsAsync(
                connection, monthlyPeriodStart, monthlyPeriodEnd, cancellationToken)
                .ConfigureAwait(false);
        List<RequestStatusReportValue> requestStatuses =
            await ReadRequestStatusesAsync(connection, cancellationToken).ConfigureAwait(false);

        long approved = CountStatus(requestStatuses, "Approved");
        long declined = CountStatus(requestStatuses, "Declined") +
                        CountStatus(requestStatuses, "Rejected");
        long pending = CountStatus(requestStatuses, "Pending");

        return new BloodBankReportData(
            donors,
            donations,
            availableUnits,
            requests,
            approved,
            declined,
            pending,
            generatedAt,
            monthlyPeriodStart,
            monthlyPeriodEnd,
            inventory,
            donationsByType,
            monthlyDonations,
            requestStatuses);
    }

    private static async Task<(long Donors, long Donations, long AvailableUnits, long Requests)>
        ReadSummaryAsync(SqlConnection connection, CancellationToken cancellationToken)
    {
        const string query = @"
            SELECT
                (SELECT COUNT_BIG(*) FROM Donors),
                (SELECT COUNT_BIG(*) FROM Donations WHERE DonationStatus = @Completed),
                (SELECT COALESCE(SUM(CONVERT(bigint, AvailableUnits)), 0) FROM Inventory),
                (SELECT COUNT_BIG(*) FROM BloodRequests)";

        using SqlCommand command = new(query, connection);
        command.Parameters.Add("@Completed", SqlDbType.NVarChar, 20).Value = "Completed";
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new InvalidOperationException("The report summary query returned no result.");
        }

        return (reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2), reader.GetInt64(3));
    }

    private static async Task<List<BloodTypeReportValue>> ReadBloodTypeValuesAsync(
        SqlConnection connection,
        bool donations,
        CancellationToken cancellationToken)
    {
        string valueColumn = donations ? "COUNT_BIG(d.DonationID)" : "COALESCE(i.AvailableUnits, 0)";
        string joins = donations
            ? "LEFT JOIN Donations d ON d.BloodType = bloodTypes.BloodType AND d.DonationStatus = @Completed"
            : "LEFT JOIN Inventory i ON i.BloodType = bloodTypes.BloodType";
        string groupBy = donations ? "GROUP BY bloodTypes.SortOrder, bloodTypes.BloodType" : string.Empty;
        string query = $@"
            SELECT bloodTypes.BloodType, {valueColumn} AS Value
            FROM (VALUES
                (1, @BloodType1), (2, @BloodType2), (3, @BloodType3), (4, @BloodType4),
                (5, @BloodType5), (6, @BloodType6), (7, @BloodType7), (8, @BloodType8)
            ) AS bloodTypes(SortOrder, BloodType)
            {joins}
            {groupBy}
            ORDER BY bloodTypes.SortOrder";

        using SqlCommand command = new(query, connection);
        AddBloodTypeParameters(command);
        if (donations)
        {
            command.Parameters.Add("@Completed", SqlDbType.NVarChar, 20).Value = "Completed";
        }

        List<BloodTypeReportValue> values = new(BloodTypes.Length);
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            values.Add(new BloodTypeReportValue(reader.GetString(0), Convert.ToInt64(reader.GetValue(1))));
        }

        return values;
    }

    private static async Task<List<MonthlyDonationReportValue>> ReadMonthlyDonationsAsync(
        SqlConnection connection,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken)
    {
        const string query = @"
            SELECT DATEFROMPARTS(YEAR(DonationDate), MONTH(DonationDate), 1) AS DonationMonth,
                   COUNT_BIG(*) AS DonationCount
            FROM Donations
            WHERE DonationStatus = @Completed
              AND DonationDate >= @StartDate
              AND DonationDate < @EndDate
            GROUP BY YEAR(DonationDate), MONTH(DonationDate)
            ORDER BY DonationMonth";

        using SqlCommand command = new(query, connection);
        command.Parameters.Add("@Completed", SqlDbType.NVarChar, 20).Value = "Completed";
        command.Parameters.Add("@StartDate", SqlDbType.Date).Value = start;
        command.Parameters.Add("@EndDate", SqlDbType.Date).Value = end;

        Dictionary<DateTime, long> monthlyCounts = new();
        using (SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
        {
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                monthlyCounts.Add(reader.GetDateTime(0), reader.GetInt64(1));
            }
        }

        List<MonthlyDonationReportValue> values = new(12);
        for (DateTime month = start; month < end; month = month.AddMonths(1))
        {
            values.Add(new MonthlyDonationReportValue(
                month, monthlyCounts.TryGetValue(month, out long count) ? count : 0));
        }

        return values;
    }

    private static async Task<List<RequestStatusReportValue>> ReadRequestStatusesAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        const string query = @"
            SELECT Status, COUNT_BIG(*) AS RequestCount
            FROM BloodRequests
            GROUP BY Status
            ORDER BY Status";

        using SqlCommand command = new(query, connection);
        List<RequestStatusReportValue> values = new();
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            values.Add(new RequestStatusReportValue(reader.GetString(0), reader.GetInt64(1)));
        }

        return values;
    }

    private static long CountStatus(IEnumerable<RequestStatusReportValue> statuses, string status)
    {
        return statuses
            .Where(item => string.Equals(item.Status, status, StringComparison.OrdinalIgnoreCase))
            .Sum(item => item.RequestCount);
    }

    private static void AddBloodTypeParameters(SqlCommand command)
    {
        for (int index = 0; index < BloodTypes.Length; index++)
        {
            command.Parameters.Add($"@BloodType{index + 1}", SqlDbType.NVarChar, 3).Value = BloodTypes[index];
        }
    }
}
