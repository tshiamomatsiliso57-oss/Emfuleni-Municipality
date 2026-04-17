namespace EmfuleniServiceDesk
{
    // This class is basically just a container to hold all the details 
    // about a specific maintenance job (like a burst pipe or power out).
    public class ServiceRequest
    {
        // We need to link this request to a specific person from our Resident list.
        public Resident Resident { get; set; }

        // What's the actual issue? (e.g., "Water Leak")
        public string RequestType { get; set; }

        // Using numbers here so we can do math with them later (Urgency Score).
        public int PriorityLevel { get; set; } // Remember: Keep this between 1 and 5
        public int SeverityLevel { get; set; } // Remember: Keep this between 1 and 10

        // How long we think it will take to fix.
        public int EstimatedHours { get; set; }

        // The Constructor: This is where we actually "build" the request 
        // using the data we get from the user in Program.cs.
        public ServiceRequest(Resident resident, string type, int priority, int severity, int hours)
        {
            // Taking the values from the parameters and saving them into our properties.
            Resident = resident;
            RequestType = type;
            PriorityLevel = priority;
            SeverityLevel = severity;
            EstimatedHours = hours;
        }
    }
}