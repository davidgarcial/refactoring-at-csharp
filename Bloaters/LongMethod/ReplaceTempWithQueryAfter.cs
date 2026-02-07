using System;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// AFTER: Replace Temp with Query
    /// Temporary variables are replaced with method calls (queries)
    /// This makes it easier to extract methods since we eliminate temp dependencies
    /// Each calculation can now be a separate method that calls other methods as needed
    /// </summary>
    public class PriceCalculatorAfter
    {
        private const decimal TaxRate = 0.08m;
        private const decimal LuxuryTaxThreshold = 1000m;
        private const decimal LuxuryTaxRate = 0.15m;

        private int _quantity;
        private decimal _itemPrice;

        public decimal CalculateTotal(int quantity, decimal itemPrice)
        {
            _quantity = quantity;
            _itemPrice = itemPrice;

            // Instead of storing temps, we call query methods
            // Each method can be extracted cleanly without parameter dependencies
            decimal finalPrice = GetDiscountedPrice() + GetTax();

            PrintBreakdown();

            return finalPrice;
        }

        // Replaced temp variable with query method
        private decimal GetBasePrice()
        {
            return _quantity * _itemPrice;
        }

        // Replaced temp variable with query method
        private decimal GetDiscountFactor()
        {
            decimal basePrice = GetBasePrice(); // Can call other query methods

            if (basePrice > 1000)
                return 0.95m;

            if (basePrice > 500)
                return 0.98m;

            return 1.0m;
        }

        // Replaced temp variable with query method
        private decimal GetDiscountedPrice()
        {
            return GetBasePrice() * GetDiscountFactor();
        }

        // Replaced temp variable with query method
        private decimal GetTax()
        {
            decimal discountedPrice = GetDiscountedPrice();

            if (discountedPrice > LuxuryTaxThreshold)
                return discountedPrice * LuxuryTaxRate;

            return discountedPrice * TaxRate;
        }

        private void PrintBreakdown()
        {
            Console.WriteLine($"Base Price: ${GetBasePrice():F2}");
            Console.WriteLine($"Discount Factor: {GetDiscountFactor():P0}");
            Console.WriteLine($"Price after Discount: ${GetDiscountedPrice():F2}");
            Console.WriteLine($"Tax: ${GetTax():F2}");
            Console.WriteLine($"Final Price: ${GetDiscountedPrice() + GetTax():F2}");
        }
    }
}
