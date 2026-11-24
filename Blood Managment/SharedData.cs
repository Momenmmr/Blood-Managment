namespace Blood_Managment
{
    public static class SharedData
    {
        public static List<DonorRecord> Donors { get; } = new();
        public static List<DonationRecord> Donations { get; } = new();
        public static List<RequestItem> Requests { get; } = new();

        public static event EventHandler? DataChanged;

        public static void NotifyDataChanged()
        {
            DataChanged?.Invoke(null, EventArgs.Empty);
        }
    }

    public sealed class DonorRecord
    {
        public DonorRecord(string donorId, string name, int age, string bloodType, string phone)
        {
            DonorId = donorId;
            Name = name;
            Age = age;
            BloodType = bloodType;
            Phone = phone;
        }

        public string DonorId { get; }
        public string Name { get; }
        public int Age { get; }
        public string BloodType { get; }
        public string Phone { get; }
        public string LastDonation { get; set; } = "Never";
    }

    public sealed class DonationRecord
    {
        public DonationRecord(string donationId, string donorId, string bloodType, int units, DateTime donationDate, string status, bool inventoryApplied)
        {
            DonationId = donationId;
            DonorId = donorId;
            BloodType = bloodType;
            Units = units;
            DonationDate = donationDate;
            Status = status;
            InventoryApplied = inventoryApplied;
        }

        public string DonationId { get; }
        public string DonorId { get; }
        public string BloodType { get; }
        public int Units { get; }
        public DateTime DonationDate { get; }
        public string Status { get; set; }
        public bool InventoryApplied { get; set; }
    }

    public sealed record RequestItem(
        string RequestId,
        string PatientName,
        string Hospital,
        string BloodType,
        int UnitsRequired,
        string RequestDate,
        string Priority,
        string Status);
}
