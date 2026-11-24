namespace Blood_Managment
{
    public sealed class InventoryStock
    {
        public InventoryStock(string bloodType, int availableUnits, int reservedUnits)
        {
            BloodType = bloodType;
            AvailableUnits = availableUnits;
            ReservedUnits = reservedUnits;
        }

        public string BloodType { get; }
        public int AvailableUnits { get; private set; }
        public int ReservedUnits { get; }
        public int TotalUnits => AvailableUnits + ReservedUnits;
        public string Status => AvailableUnits switch
        {
            <= 0 => "Critical",
            < 10 => "Low Stock",
            _ => "Available"
        };

        internal void AddAvailableUnits(int units)
        {
            AvailableUnits += units;
        }
    }

    public static class InventoryManager
    {
        private static readonly Dictionary<string, InventoryStock> stocks = new(StringComparer.OrdinalIgnoreCase)
        {
            ["A+"] = new InventoryStock("A+", 0, 0),
            ["A-"] = new InventoryStock("A-", 0, 0),
            ["B+"] = new InventoryStock("B+", 0, 0),
            ["B-"] = new InventoryStock("B-", 0, 0),
            ["AB+"] = new InventoryStock("AB+", 0, 0),
            ["AB-"] = new InventoryStock("AB-", 0, 0),
            ["O+"] = new InventoryStock("O+", 0, 0),
            ["O-"] = new InventoryStock("O-", 0, 0)
        };

        private static readonly HashSet<string> completedDonationIds = new(StringComparer.OrdinalIgnoreCase);

        public static event EventHandler? InventoryChanged;

        public static IReadOnlyList<InventoryStock> GetAllStocks()
        {
            return stocks.Values.ToArray();
        }

        public static bool TryCompleteDonation(string donationId, string bloodType, int units, out string error)
        {
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(donationId))
            {
                error = "A donation ID is required.";
                return false;
            }

            if (!stocks.TryGetValue(bloodType, out InventoryStock? stock))
            {
                error = "The blood type is not valid.";
                return false;
            }

            if (units <= 0)
            {
                error = "Units donated must be positive.";
                return false;
            }

            if (completedDonationIds.Contains(donationId))
            {
                error = "This donation has already been completed.";
                return false;
            }

            stock.AddAvailableUnits(units);
            completedDonationIds.Add(donationId);
            InventoryChanged?.Invoke(null, EventArgs.Empty);
            return true;
        }
    }
}
