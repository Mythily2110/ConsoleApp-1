using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Maximum Heart Rate Calculator ===");

        // Ask user for age
        Console.Write("Enter your age: ");
        string? input = Console.ReadLine();  // Nullable string to avoid warnings

        // Validate input
        if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int age) && age > 0)
        {
            // Formula: Maximum Heart Rate = 220 - age
            int maxHeartRate = 220 - age;
            Console.WriteLine($"Your maximum heart rate is: {maxHeartRate} bpm");
        }
        else
        {
            Console.WriteLine("Invalid input! Please enter a valid positive number for age.");
        }

        // Keep console open
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}

