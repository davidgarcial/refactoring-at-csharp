using System;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// AFTER: Introduce Parameter Object
    /// Related parameters are grouped into cohesive objects
    /// This reduces the parameter count and makes extraction easier
    /// </summary>
    public class ReportGeneratorAfter
    {
        public void GenerateCustomerReport(
            CustomerInfo customer,
            Address address,
            ReportOptions options)
        {
            ValidateCustomerInfo(customer);
            ValidateAddress(address);
            ValidateDateRange(options);
            PrintReportHeader(customer, address, options);

            if (options.IncludeDetails)
            {
                Console.WriteLine("Detailed report data...");
            }
        }

        private void ValidateCustomerInfo(CustomerInfo customer)
        {
            if (string.IsNullOrEmpty(customer.FirstName) || string.IsNullOrEmpty(customer.LastName))
                throw new ArgumentException("Customer name is required");

            if (string.IsNullOrEmpty(customer.Email))
                throw new ArgumentException("Email is required");
        }

        private void ValidateAddress(Address address)
        {
            if (string.IsNullOrEmpty(address.Street) || string.IsNullOrEmpty(address.City) ||
                string.IsNullOrEmpty(address.State) || string.IsNullOrEmpty(address.ZipCode))
                throw new ArgumentException("Complete address is required");
        }

        private void ValidateDateRange(ReportOptions options)
        {
            if (options.StartDate > options.EndDate)
                throw new ArgumentException("Start date must be before end date");
        }

        private void PrintReportHeader(CustomerInfo customer, Address address, ReportOptions options)
        {
            Console.WriteLine($"=== Customer Report ===");
            Console.WriteLine($"Name: {customer.FirstName} {customer.LastName}");
            Console.WriteLine($"Email: {customer.Email}");
            Console.WriteLine($"Phone: {customer.Phone}");
            Console.WriteLine($"Address: {address.Street}, {address.City}, {address.State} {address.ZipCode}");
            Console.WriteLine($"Period: {options.StartDate:d} to {options.EndDate:d}");
            Console.WriteLine($"Format: {options.ReportFormat}");
            Console.WriteLine();
        }
    }

    // Parameter objects group related data
    public class CustomerInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
    }

    public class ReportOptions
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ReportFormat { get; set; }
        public bool IncludeDetails { get; set; }
    }
}
