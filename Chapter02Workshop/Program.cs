using System;
using System.Globalization;

namespace ProductCalculatorWorkshop
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal DiscountRate = 0.10m;
            const decimal MinimumDiscount = 1000m;

            // TODO 1: Read product name

            // TODO 2: Read unit price

            // TODO 3: Read quantity

            // TODO 4: Validation

            // TODO 5a: Total and discount

            // TODO 5b: VAT and net amount

            // TODO 6: Output
        }
    }
}