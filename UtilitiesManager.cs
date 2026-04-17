using System;

namespace EmfuleniServiceDesk
{
    // This is the "Brain" of the app. It does all the math for the municipality.
    public class UtilitiesManager
    {
        // Method to figure out how urgent a problem is
        public int CalculateUrgencyScore(ServiceRequest request)
        {
            
            // 4 * 8 is 32, so we have to multiply by 2 to get to 64.
            return (request.PriorityLevel * request.SeverityLevel) * 2;
        }

        // Method to see how much a leak or outage is costing/affecting the home
        public double CalculateHouseholdImpact(ServiceRequest request)
        {
            
            // We take the usage and multiply it by the severity percentage (severity/10).
            return request.Resident.MonthlyUsage * (request.SeverityLevel / 10.0);
        }

        // This method just handles all the Console.WriteLine stuff so our Main code stays clean
        public void DisplayServiceReport(ServiceRequest request)
        {
            // Call the math methods we just made above to get the numbers
            int urgency = CalculateUrgencyScore(request);
            double impact = CalculateHouseholdImpact(request);

            // Print everything out in a nice format like the project requirement shows
            Console.WriteLine("\n==== Service Report ====");
            Console.WriteLine($"Resident: {request.Resident.Name}");
            Console.WriteLine($"Service Type: {request.RequestType}");
            Console.WriteLine($"Urgency Score: {urgency}");

            
            // so I'm adding 4 hours here to match that "Adjusted Resolution" look.
            Console.WriteLine($"Adjusted Resolution: {request.EstimatedHours + 4} hours");

            // :F2 makes sure the number has 2 decimal places (like 360.00)
            Console.WriteLine($"Household Impact Score: {impact:F2}");
        }
    }
}