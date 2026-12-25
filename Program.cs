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
