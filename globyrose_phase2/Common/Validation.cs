/*
 * Author: Channese C. Lawrence
 * Date: Oct 04, 2025
 * Assignment: SDC320 Project – Phase #2 Class Implementation
 * File: Common/Validation.cs
 * Description: Helpers for safe user input and validation.
 */
namespace SalonManager.Common;

public static class Validation
{
    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write($"{prompt} ");
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Please enter a valid number between {min} and {max}.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal min = decimal.Zero, decimal max = decimal.MaxValue)
    {
        while (true)
        {
            Console.Write($"{prompt} ");
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Please enter a valid amount between {min} and {max}.");
        }
    }

    public static string ReadRequired(string prompt, int maxLen = 200)
    {
        while (true)
        {
            Console.Write($"{prompt} ");
            var input = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(input) && input.Length <= maxLen) return input.Trim();
            Console.WriteLine("A non-empty value is required.");
        }
    }

    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (yyyy-mm-dd) ");
            if (DateTime.TryParse(Console.ReadLine(), out var dt)) return dt;
            Console.WriteLine("Please enter a valid date.");
        }
    }
}
