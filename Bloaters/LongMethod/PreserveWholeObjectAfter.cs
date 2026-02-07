using System;

namespace RefactoringCourse.Bloaters.LongMethod
{
    /// <summary>
    /// AFTER: Preserve Whole Object
    /// Instead of passing individual fields, we pass the entire object
    /// This makes the code more maintainable and flexible
    /// </summary>
    public class TemperatureMonitorAfter
    {
        public void CheckTemperature(DayTemperature temperature)
        {
            // Pass the whole object instead of extracting fields
            if (!IsTemperatureWithinRange(temperature))
            {
                SendAlert(temperature);
                LogWarning(temperature);
                UpdateDashboard(temperature);
            }

            // If DayTemperature gets new fields, these methods don't need to change
            // The methods can access new fields if needed without signature changes
        }

        private bool IsTemperatureWithinRange(DayTemperature temperature)
        {
            return temperature.High <= 85 && temperature.Low >= 32;
        }

        private void SendAlert(DayTemperature temperature)
        {
            Console.WriteLine($"ALERT: Temperature out of range at {temperature.Location}");
            Console.WriteLine($"Date: {temperature.Date:d}");
            Console.WriteLine($"High: {temperature.High}°F, Low: {temperature.Low}°F");
        }

        private void LogWarning(DayTemperature temperature)
        {
            Console.WriteLine($"WARNING logged: {temperature.Location} on {temperature.Date:d} - " +
                            $"H:{temperature.High}°F L:{temperature.Low}°F");
        }

        private void UpdateDashboard(DayTemperature temperature)
        {
            Console.WriteLine($"Dashboard updated: {temperature.Location} - {temperature.Date:d} - " +
                            $"{temperature.High}°F/{temperature.Low}°F");
        }
    }

    // Benefits of Preserve Whole Object:
    // 1. Shorter parameter lists
    // 2. More flexible - can add fields without changing method signatures
    // 3. More cohesive - keeps related data together
    // 4. Easier to understand - clear what data is being worked with
}
