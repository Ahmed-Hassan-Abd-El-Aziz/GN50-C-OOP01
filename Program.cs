namespace GN50_C_OOP01_C_OOP01;

// Shape required by the instructor's recording: one repository per assignment, each numbered
// requirement inside a #region with the requirement text from the sheet above it.
// The sheet numbers its requirements 1, 2, 2, 3, 5, 6: it repeats 2 and skips 4. The regions
// carry the sheet's own labels so what he submits matches what the mentor reads.
internal class Program
{
    #region Requirement 1
    // 1.Create a DeliveryAddress struct with: •City of type string. •Street of type string.
    // •BuildingNumber of type int. •A constructor that initializes all fields. •A GetFullAddress()
    // method that returns the complete address as one string. Create one DeliveryAddress value,
    // copy it into a second variable, modify the copy, and print both values to prove that the
    // original did not change.
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";
    }
    #endregion

    #region Requirement 2 - Create a Shipment struct
    // 2.Ceate a Shipment struct The struct should contain the following private fields: ●
    // TrackingCode ● Description ● Weight ● DeliveryFee It should also contain a public property: ●
    // Destination (DeliveryAddress) Apply proper encapsulation using public properties with the
    // following validation rules: ● TrackingCode cannot be null, empty, or whitespace. ●
    // Description cannot be null, empty, or whitespace. ● Weight must be greater than 0. ●
    // DeliveryFee must be greater than 0. ● If an invalid value is assigned, keep the previous
    // valid value. Add the following properties: ● TrackingCode: read-only from outside the struct.
    // ● Description: read/write property with validation. ● Weight: read/write property with
    // validation. ● DeliveryFee: public getter and private setter. ● Destination: public read/write
    // property. ● EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5) The
    // EstimatedCost value must be calculated when requested and must not be stored in a separate
    // field
    public struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode => _trackingCode;   // read-only from outside

        public string Description
        {
            get => _description;
            set { if (!string.IsNullOrWhiteSpace(value)) _description = value; }
        }

        public decimal Weight
        {
            get => _weight;
            set { if (value > 0) _weight = value; }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set { if (value > 0) _deliveryFee = value; }
        }

        public DeliveryAddress Destination { get; set; }

        #region Requirement 2 - Add constructor overloading to Shipment
        // 2.Add constructor overloading to Shipment: •The first constructor receives only
        // trackingCode. • The first constructor uses default values: Description = "Unknown",
        // Weight = 1, DeliveryFee = 50, and a default destination. •The second constructor receives
        // trackingCode, description, weight, deliveryFee, and destination. •Each constructor must
        // initialize the object with valid data.
        public Shipment(string trackingCode)
            : this(trackingCode, "Unnamed shipment", 1m, 1m, default)
        {
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : this()
        {
            _trackingCode = string.Empty;
            _description = string.Empty;
            _weight = 0m;
            _deliveryFee = 0m;
            TrackingCodeInit(trackingCode);
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        private void TrackingCodeInit(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be empty.");
            _trackingCode = trackingCode;
        }
        #endregion

        #region Requirement 3 - Add the following methods to Shipment
        // 3.Add the following methods to Shipment: •UpdateDeliveryFee(decimal newFee): updates the
        // fee only when newFee is greater than 0. •PrintShipment(): prints all shipment
        // information, including the estimated cost.
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                _deliveryFee = newFee;
        }

        public decimal EstimatedCost() => _deliveryFee + (_weight * 5);

        public void PrintShipment()
        {
            Console.WriteLine($"  {TrackingCode} | {Description} | {Weight} kg | fee {DeliveryFee:N2} | cost {EstimatedCost():N2} | {Destination.GetFullAddress()}");
        }
        #endregion
    }
    #endregion

    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value > 0)
                return value;
            Console.WriteLine("  Invalid number, try again.");
        }
    }
}
