using System;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// BEFORE: Introduce Parameter Object
    /// This method has too many individual parameters that are related
    /// The long parameter list makes it hard to extract methods and maintain the code
    /// </summary>
    public class ReportGeneratorBefore
    {
        public void GenerateCustomerReport(
            string firstName,
            string lastName,
            string email,
            string phone,
            string street,
            string city,
            string state,
            string zipCode,
            DateTime startDate,
            DateTime endDate,
            string reportFormat,
            bool includeDetails)
        {
            // Validate customer info
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                throw new ArgumentException("Customer name is required");

            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email is required");

            // Validate address
            if (string.IsNullOrEmpty(street) || string.IsNullOrEmpty(city) ||
                string.IsNullOrEmpty(state) || string.IsNullOrEmpty(zipCode))
                throw new ArgumentException("Complete address is required");

            // Validate date range
            if (startDate > endDate)
                throw new ArgumentException("Start date must be before end date");

            // Generate report header
            Console.WriteLine($"=== Customer Report ===");
            Console.WriteLine($"Name: {firstName} {lastName}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Phone: {phone}");
            Console.WriteLine($"Address: {street}, {city}, {state} {zipCode}");
            Console.WriteLine($"Period: {startDate:d} to {endDate:d}");
            Console.WriteLine($"Format: {reportFormat}");
            Console.WriteLine();

            // If we wanted to extract methods, we'd have to pass many parameters
            // For example: ValidateCustomerInfo(firstName, lastName, email, phone)
            // Or: ValidateAddress(street, city, state, zipCode)
            // Or: PrintReportHeader(firstName, lastName, email, phone, street, city, state, zipCode, startDate, endDate, reportFormat)

            if (includeDetails)
            {
                Console.WriteLine("Detailed report data...");
            }
        }
    }
}
