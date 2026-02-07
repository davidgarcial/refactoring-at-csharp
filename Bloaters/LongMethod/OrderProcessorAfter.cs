using System;
using System.Collections.Generic;
using System.Linq;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// AFTER: Refactored version using Extract Method technique
    /// The long method has been split into smaller, focused methods with descriptive names
    /// Each method has a single responsibility and is easy to understand
    /// </summary>
    public class OrderProcessorAfter
    {
        public void ProcessOrder(Order order, Customer customer)
        {
            ValidateCustomer(customer);
            ValidateOrder(order);

            decimal subtotal = CalculateSubtotal(order);
            decimal discount = CalculateDiscount(subtotal, customer);
            decimal tax = CalculateTax(subtotal, discount, customer);
            decimal shipping = CalculateShipping(subtotal);
            decimal total = subtotal - discount + tax + shipping;

            UpdateOrderTotals(order, subtotal, discount, tax, shipping, total);
            SaveOrderToDatabase(order);
            SendConfirmationEmail(order, customer, total);
            UpdateInventory(order);
            LogTransaction();
        }

        private void ValidateCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));
            if (string.IsNullOrEmpty(customer.Email))
                throw new ArgumentException("Customer email is required");
            if (customer.Id <= 0)
                throw new ArgumentException("Invalid customer ID");
        }

        private void ValidateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));
            if (order.Items == null || !order.Items.Any())
                throw new ArgumentException("Order must contain at least one item");
            if (order.Items.Any(i => i.Quantity <= 0))
                throw new ArgumentException("All items must have positive quantity");
        }

        private decimal CalculateSubtotal(Order order)
        {
            decimal subtotal = 0;
            foreach (var item in order.Items)
            {
                subtotal += item.Price * item.Quantity;
            }
            return subtotal;
        }

        private decimal CalculateDiscount(decimal subtotal, Customer customer)
        {
            if (customer.IsVip)
                return subtotal * 0.15m; // 15% VIP discount

            if (customer.YearsAsMember > 5)
                return subtotal * 0.10m; // 10% loyalty discount

            if (subtotal > 100)
                return subtotal * 0.05m; // 5% bulk discount

            return 0;
        }

        private decimal CalculateTax(decimal subtotal, decimal discount, Customer customer)
        {
            decimal taxRate = GetTaxRateForState(customer.State);
            return (subtotal - discount) * taxRate;
        }

        private decimal GetTaxRateForState(string state)
        {
            return state switch
            {
                "CA" => 0.0725m,
                "NY" => 0.08875m,
                "TX" => 0.0625m,
                _ => 0.08m
            };
        }

        private decimal CalculateShipping(decimal subtotal)
        {
            if (subtotal < 50)
                return 10;

            if (subtotal < 100)
                return 5;

            return 0; // Free shipping for orders over $100
        }

        private void UpdateOrderTotals(Order order, decimal subtotal, decimal discount,
                                       decimal tax, decimal shipping, decimal total)
        {
            order.Subtotal = subtotal;
            order.Discount = discount;
            order.Tax = tax;
            order.Shipping = shipping;
            order.Total = total;
            order.ProcessedDate = DateTime.Now;
        }

        private void SaveOrderToDatabase(Order order)
        {
            Console.WriteLine($"Saving order {order.Id} to database...");
            Console.WriteLine($"Subtotal: ${order.Subtotal:F2}");
            Console.WriteLine($"Discount: ${order.Discount:F2}");
            Console.WriteLine($"Tax: ${order.Tax:F2}");
            Console.WriteLine($"Shipping: ${order.Shipping:F2}");
            Console.WriteLine($"Total: ${order.Total:F2}");
        }

        private void SendConfirmationEmail(Order order, Customer customer, decimal total)
        {
            Console.WriteLine($"Sending confirmation email to {customer.Email}...");
            string emailBody = BuildEmailBody(order, total);
            Console.WriteLine(emailBody);
        }

        private string BuildEmailBody(Order order, decimal total)
        {
            return $"Thank you for your order!\n\n" +
                   $"Order ID: {order.Id}\n" +
                   $"Total: ${total:F2}\n" +
                   $"Items: {order.Items.Count}\n\n" +
                   $"Your order will be shipped soon.";
        }

        private void UpdateInventory(Order order)
        {
            foreach (var item in order.Items)
            {
                Console.WriteLine($"Reducing inventory for item {item.ProductId} by {item.Quantity}");
            }
        }

        private void LogTransaction()
        {
            Console.WriteLine($"Transaction logged at {DateTime.Now}");
        }
    }
}
