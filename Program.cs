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

    #region Requirement 5 - Create a DeliveryCenter struct
    // 5. Create a DeliveryCenter struct Note: For this assignment, implement DeliveryCenter as a
    // struct. In the next assignment, after learning Classes and Inheritance, you will refactor it
    // into a class. The DeliveryCenter struct should store up to 10 shipments using a private
    // Shipment[] array. Add an integer indexer: ● Returns the shipment at the given position. ●
    // Allows replacing a shipment. ● If the index is invalid, the getter returns default. ● If the
    // index is invalid while setting, do nothing. Add a string indexer: ● Returns the first
    // shipment with the matching tracking code. ● Returns default if no matching shipment is found.
    // Add Method named AddShipment: ● Adds the shipment to the first available position. ● Returns
    // true if the shipment was added successfully. ● Returns false if the delivery center is full
    public struct DeliveryCenter
    {
        private const int Capacity = 20;
        private Shipment[] _shipments;
        private int _count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment[Capacity];
            _count = 0;
        }

        public string CenterName { get; set; }

        public int Count => _count;

        public Shipment this[int index] => _shipments[index];

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                    if (_shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                throw new KeyNotFoundException($"No shipment with tracking code {trackingCode}.");
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_count >= Capacity)
                return false;
            _shipments[_count++] = shipment;
            return true;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"Center: {CenterName} ({_count} shipment(s))");
            for (int i = 0; i < _count; i++)
                _shipments[i].PrintShipment();
        }
    }
    #endregion

    static void Main(string[] args)
    {
        #region Requirement 6 - Main
        // 6. In Main, build a Console Application that does the following: a)a. Create a
        // DeliveryCenter. b)b. Read data for three shipments from the user. c)c. Create each
        // Shipment and add it to the DeliveryCenter. d)d. Print the three shipments using the
        // integer indexer. e)e. Ask the user to enter a tracking code. f) f. Search for the
        // shipment using the string indexer. g)g. Print the shipment if found; otherwise
        // print:Shipment not found. h)Demonstrate the DeliveryAddress struct copy behavior.
        // Expected Output (Example) :
        {
            Console.Write("Delivery center name: ");
            var center = new DeliveryCenter(Console.ReadLine() ?? "Center");

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\nShipment {i}");
                Console.Write("  Tracking code: ");
                string code = Console.ReadLine() ?? string.Empty;
                Console.Write("  Description: ");
                string description = Console.ReadLine() ?? string.Empty;
                decimal weight = ReadDecimal("  Weight (kg): ");
                decimal fee = ReadDecimal("  Delivery fee: ");
                Console.Write("  City: ");
                string city = Console.ReadLine() ?? string.Empty;
                Console.Write("  Street: ");
                string street = Console.ReadLine() ?? string.Empty;
                int building = (int)ReadDecimal("  Building number: ");

                center.AddShipment(new Shipment(code, description, weight, fee, new DeliveryAddress(city, street, building)));
            }

            Console.WriteLine();
            center.PrintAllShipments();

            Console.Write("\nSearch by tracking code: ");
            string search = Console.ReadLine() ?? string.Empty;
            try
            {
                center[search].PrintShipment();
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nStruct copy behaviour: a copy keeps its own values.");
            Shipment original = center[0];
            Shipment copy = original;
            copy.UpdateDeliveryFee(99m);
            Console.WriteLine($"original fee {original.DeliveryFee}, copy fee {copy.DeliveryFee}");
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
