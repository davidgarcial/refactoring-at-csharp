using System;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// BEFORE: Replace Temp with Query
    /// This example shows a method with temporary variables that make it hard to extract smaller methods
    /// The temps create dependencies that prevent clean extraction
    /// </summary>
    public class PriceCalculatorBefore
    {
        private const decimal TaxRate = 0.08m;
        private const decimal LuxuryTaxThreshold = 1000m;
        private const decimal LuxuryTaxRate = 0.15m;

        public decimal CalculateTotal(int quantity, decimal itemPrice)
        {
            // Temporary variables that make extraction difficult
            decimal basePrice = quantity * itemPrice;

            // Discount logic depends on basePrice temp
            decimal discountFactor = 0;
            if (basePrice > 1000)
            {
                discountFactor = 0.95m;
            }
            else if (basePrice > 500)
            {
                discountFactor = 0.98m;
            }
            else
            {
                discountFactor = 1.0m;
            }

            decimal discountedPrice = basePrice * discountFactor;

            // Tax logic depends on discountedPrice temp
            decimal tax;
            if (discountedPrice > LuxuryTaxThreshold)
            {
                tax = discountedPrice * LuxuryTaxRate;
            }
            else
            {
                tax = discountedPrice * TaxRate;
            }

            decimal finalPrice = discountedPrice + tax;

            // Hard to extract methods because of all the temp variable dependencies
            // For example, to extract discount calculation, we'd need to pass basePrice
            // To extract tax calculation, we'd need to pass discountedPrice
            // Each extraction requires more parameters

            Console.WriteLine($"Base Price: ${basePrice:F2}");
            Console.WriteLine($"Discount Factor: {discountFactor:P0}");
            Console.WriteLine($"Price after Discount: ${discountedPrice:F2}");
            Console.WriteLine($"Tax: ${tax:F2}");
            Console.WriteLine($"Final Price: ${finalPrice:F2}");

            return finalPrice;
        }
    }
}
