using System;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// BEFORE: Preserve Whole Object
    /// This example shows methods that extract individual fields from objects
    /// and pass them as separate parameters, making the code verbose and fragile
    /// </summary>
    public class TemperatureMonitorBefore
    {
        public void CheckTemperature(DayTemperature temperature)
        {
            // Extracting individual fields instead of passing the whole object
            int high = temperature.High;
            int low = temperature.Low;
            string location = temperature.Location;
            DateTime date = temperature.Date;

            // Passing individual fields makes method signatures long and fragile
            bool isWithinRange = IsTemperatureWithinRange(high, low);

            if (!isWithinRange)
            {
                SendAlert(high, low, location, date);
                LogWarning(high, low, location, date);
                UpdateDashboard(high, low, location, date);
            }

            // If DayTemperature gets a new field (like humidity),
            // we'd need to update all these method signatures
        }

        private bool IsTemperatureWithinRange(int high, int low)
        {
            return high <= 85 && low >= 32;
        }

        private void SendAlert(int high, int low, string location, DateTime date)
        {
            Console.WriteLine($"ALERT: Temperature out of range at {location}");
            Console.WriteLine($"Date: {date:d}");
            Console.WriteLine($"High: {high}°F, Low: {low}°F");
        }

        private void LogWarning(int high, int low, string location, DateTime date)
        {
            Console.WriteLine($"WARNING logged: {location} on {date:d} - H:{high}°F L:{low}°F");
        }

        private void UpdateDashboard(int high, int low, string location, DateTime date)
        {
            Console.WriteLine($"Dashboard updated: {location} - {date:d} - {high}°F/{low}°F");
        }
    }

    public class DayTemperature
    {
        public int High { get; set; }
        public int Low { get; set; }
        public string Location { get; set; }
        public DateTime Date { get; set; }
        // If we add more properties, all methods using individual fields need updates
        // public int Humidity { get; set; }
        // public int WindSpeed { get; set; }
    }
}
