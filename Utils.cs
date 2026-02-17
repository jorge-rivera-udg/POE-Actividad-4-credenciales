namespace UDG.POE
{
    /// <summary>
    /// Placeholder for user-defined static utility methods.
    /// Add your static methods here.
    /// </summary>
    public class Utils
    {
        // Add your static utility methods here.

        public static int ParseInt(string text)
        {
            Console.WriteLine(text);
            try
            {
                return int.Parse(Console.ReadLine() ?? "0");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
                return 0; // Default value
            }
        }

        public static double ParseDouble(string text)
        {
            Console.WriteLine(text);
            try
            {
                return double.Parse(Console.ReadLine() ?? "0");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                return 0; // Default value
            }
        }

        public static string ParseString(string text)
        {
            Console.WriteLine(text);
            return Console.ReadLine() ?? string.Empty;
        }

        public static void menu() {
            Console.WriteLine("===============================");
            Console.WriteLine("= 1. Generar datos de usuario");
            Console.WriteLine("= 0. Salir");
            Console.WriteLine("===============================");
        }
    }
}
