
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Assignment04_StudentID
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("         SALES SUMMARY PROGRAM");
            Console.WriteLine("========================================");

            Console.Write("Enter sales: ");
            string input = Console.ReadLine() ?? string.Empty;

            string[] parts = input.Split(',');
            List<decimal> validSales = new List<decimal>();
            int invalidCount = 0;

            foreach (string rawPart in parts)
            {
                string item = rawPart.Trim();

                if (decimal.TryParse(item, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) && amount > 0)
                {
                    validSales.Add(amount);
                }
                else
                {
                    invalidCount++;
                    Console.WriteLine($"Invalid data: {item}");
                }
            }

            if (validSales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine("========================================");
                return;
            }

            decimal[] originalSales = validSales.ToArray();

            decimal total = 0m;
            decimal max = originalSales[0];
            decimal min = originalSales[0];

            for (int i = 0; i < originalSales.Length; i++)
            {
                decimal current = originalSales[i];
                total += current;

                if (current > max) max = current;
                if (current < min) min = current;
            }

            decimal average = total / originalSales.Length;

            decimal[] sortedSales = new decimal[originalSales.Length];
            Array.Copy(originalSales, sortedSales, originalSales.Length);
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            Console.WriteLine("------------- SALES SUMMARY -------------");
            Console.WriteLine($"Valid records   : {originalSales.Length}");
            Console.WriteLine($"Invalid records : {invalidCount}");
            Console.WriteLine($"Total sales     : {total:F2}");
            Console.WriteLine($"Average sales   : {average:F2}");
            Console.WriteLine($"Maximum sales   : {max:F2}");
            Console.WriteLine($"Minimum sales   : {min:F2}");

            Console.WriteLine("Original sales:");
            PrintSalesArray(originalSales);

            Console.WriteLine("Sorted sales (Descending):");
            PrintSalesArray(sortedSales);

            Console.Write("Enter amount to search: ");
            string searchInput = (Console.ReadLine() ?? string.Empty).Trim();

            int matchCount = 0;
            if (decimal.TryParse(searchInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal searchAmount))
            {
                foreach (decimal sale in originalSales)
                {
                    if (sale == searchAmount) matchCount++;
                }
            }

            Console.WriteLine($"Found: {matchCount} record(s)");
            Console.WriteLine("========================================");
        }

        static void PrintSalesArray(decimal[] sales)
        {
            for (int i = 0; i < sales.Length; i++)
            {
                if (i > 0) Console.Write(", ");
                Console.Write($"{sales[i]:F2}");
            }
            Console.WriteLine();
        }
    }
}
