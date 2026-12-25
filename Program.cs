namespace GN50_C_OOP01_C_OOP01;

// Shape required by the instructor's recording: one repository per assignment, each numbered
// requirement inside a #region with the requirement text from the sheet above it.
// The sheet numbers its requirements 1, 2, 2, 3, 5, 6: it repeats 2 and skips 4. The regions
// carry the sheet's own labels so what he submits matches what the mentor reads.
internal class Program
{
    static void Main(string[] args)
    {
    }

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
