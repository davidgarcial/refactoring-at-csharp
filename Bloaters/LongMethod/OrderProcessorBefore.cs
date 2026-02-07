using System;
using System.Collections.Generic;
using System.Linq;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// BEFORE: Example of Long Method code smell
    /// This class contains a method that does too many things and is hard to understand
    /// </summary>
    public class OrderProcessorBefore
    {
        public void ProcessOrder(Order order, Customer customer)
        {
            // Validate customer
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));
            if (string.IsNullOrEmpty(customer.Email))
                throw new ArgumentException("Customer email is required");
            if (customer.Id <= 0)
                throw new ArgumentException("Invalid customer ID");

            // Validate order
            if (order == null)
                throw new ArgumentNullException(nameof(order));
            if (order.Items == null || !order.Items.Any())
                throw new ArgumentException("Order must contain at least one item");
            if (order.Items.Any(i => i.Quantity <= 0))
                throw new ArgumentException("All items must have positive quantity");

            // Calculate subtotal
            decimal subtotal = 0;
            foreach (var item in order.Items)
            {
                subtotal += item.Price * item.Quantity;
            }

            // Apply discounts
            decimal discount = 0;
            if (customer.IsVip)
            {
                discount = subtotal * 0.15m; // 15% VIP discount
            }
            else if (customer.YearsAsMember > 5)
            {
                discount = subtotal * 0.10m; // 10% loyalty discount
            }
            else if (subtotal > 100)
            {
                discount = subtotal * 0.05m; // 5% bulk discount
            }

            // Calculate tax
            decimal taxRate = 0.08m;
            if (customer.State == "CA")
                taxRate = 0.0725m;
            else if (customer.State == "NY")
                taxRate = 0.08875m;
            else if (customer.State == "TX")
                taxRate = 0.0625m;

            decimal tax = (subtotal - discount) * taxRate;

            // Calculate shipping
            decimal shipping = 0;
            if (subtotal < 50)
            {
                shipping = 10;
            }
            else if (subtotal < 100)
            {
                shipping = 5;
            }
            // Free shipping for orders over $100

            // Calculate total
            decimal total = subtotal - discount + tax + shipping;

            // Update order
            order.Subtotal = subtotal;
            order.Discount = discount;
            order.Tax = tax;
            order.Shipping = shipping;
            order.Total = total;
            order.ProcessedDate = DateTime.Now;

            // Save to database
            Console.WriteLine($"Saving order {order.Id} to database...");
            Console.WriteLine($"Subtotal: ${subtotal:F2}");
            Console.WriteLine($"Discount: ${discount:F2}");
            Console.WriteLine($"Tax: ${tax:F2}");
            Console.WriteLine($"Shipping: ${shipping:F2}");
            Console.WriteLine($"Total: ${total:F2}");

            // Send confirmation email
            Console.WriteLine($"Sending confirmation email to {customer.Email}...");
            string emailBody = $"Thank you for your order!\n\n" +
                             $"Order ID: {order.Id}\n" +
                             $"Total: ${total:F2}\n" +
                             $"Items: {order.Items.Count}\n\n" +
                             $"Your order will be shipped soon.";
            Console.WriteLine(emailBody);

            // Update inventory
            foreach (var item in order.Items)
            {
                Console.WriteLine($"Reducing inventory for item {item.ProductId} by {item.Quantity}");
            }

            // Log the transaction
            Console.WriteLine($"Transaction logged at {DateTime.Now}");
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public List<OrderItem> Items { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal Shipping { get; set; }
        public decimal Total { get; set; }
        public DateTime ProcessedDate { get; set; }
    }

    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string State { get; set; }
        public bool IsVip { get; set; }
        public int YearsAsMember { get; set; }
    }
}
