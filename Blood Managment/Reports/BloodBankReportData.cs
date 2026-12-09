namespace Blood_Managment.Reports;

public sealed record BloodBankReportData(
    long TotalDonors,
    long TotalCompletedDonations,
    long AvailableUnits,
    long TotalRequests,
    long ApprovedRequests,
    long DeclinedRequests,
    long PendingRequests,
    DateTime GeneratedAt,
    DateTime MonthlyPeriodStart,
    DateTime MonthlyPeriodEnd,
    IReadOnlyList<BloodTypeReportValue> InventoryByBloodType,
    IReadOnlyList<BloodTypeReportValue> DonationsByBloodType,
    IReadOnlyList<MonthlyDonationReportValue> MonthlyDonations,
    IReadOnlyList<RequestStatusReportValue> RequestsByStatus);

public sealed record BloodTypeReportValue(string BloodType, long Value);

public sealed record MonthlyDonationReportValue(DateTime Month, long DonationCount);

public sealed record RequestStatusReportValue(string Status, long RequestCount);
