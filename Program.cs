using System;
using System.Collections.Generic;
using System.Linq;

namespace EmfuleniServiceDesk
{
    class Program
    {
        static void Main(string[] args)
        {
            UtilitiesManager manager = new UtilitiesManager();
            List<Resident> residents = new List<Resident>();
            List<ServiceRequest> requests = new List<ServiceRequest>();

            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            // 1. Gather Resident Details
            Console.Write("How many residents do you want to register? ");
            int resCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < resCount; i++)
            {
                Console.WriteLine($"\n--- Resident {i + 1} ---");
                Console.Write("Name: "); string name = Console.ReadLine();
                Console.Write("Address: "); string addr = Console.ReadLine();
                Console.Write("Account Number: "); string acc = Console.ReadLine();
                Console.Write("Monthly Utility Usage (kWh or litres): "); double usage = double.Parse(Console.ReadLine());

                residents.Add(new Resident(name, addr, acc, usage));
            }

            // 2. Gather Service Requests
            Console.Write("\nHow many service requests do you want to log? ");
            int reqCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < reqCount; i++)
            {
                Console.WriteLine($"\n--- Service Request {i + 1} ---");
                Console.Write($"Select resident by number (1 to {resCount}): ");
                int resIndex = int.Parse(Console.ReadLine()) - 1;

                Console.Write("Request Type (e.g., Water Outage, Burst Pipe): "); string type = Console.ReadLine();
                Console.Write("Priority Level (1-5): "); int priority = int.Parse(Console.ReadLine());
                Console.Write("Severity Level (1-10): "); int severity = int.Parse(Console.ReadLine());
                Console.Write("Estimated Resolution Hours: "); int hours = int.Parse(Console.ReadLine());

                requests.Add(new ServiceRequest(residents[resIndex], type, priority, severity, hours));
            }

            // 3. Process & Report
            ServiceRequest highestPriority = null;
            int maxUrgency = -1;

            foreach (var req in requests)
            {
                manager.DisplayServiceReport(req);
                int currentUrgency = manager.CalculateUrgencyScore(req);

                if (currentUrgency > maxUrgency)
                {
                    maxUrgency = currentUrgency;
                    highestPriority = req;
                }
            }

            // 4. Final Summary
            if (highestPriority != null)
            {
                Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");
                Console.WriteLine("Highest priority issue:");
                Console.WriteLine($"Resident: {highestPriority.Resident.Name}");
                Console.WriteLine($"Service Type: {highestPriority.RequestType}");
                Console.WriteLine($"Urgency Score: {maxUrgency}");
                Console.WriteLine($"Adjusted Resolution: {highestPriority.EstimatedHours + 2} hours");
                Console.WriteLine($"Household Impact Score: {manager.CalculateHouseholdImpact(highestPriority):F2}");
            }

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.ReadLine();
        }
    }
}