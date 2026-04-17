namespace EmfuleniServiceDesk
{
    // This class is like a digital filing cabinet for each person.
    // We use it to store their personal info and how much water/power they use.
    public class Resident
    {
        // Simple strings for the text stuff like their name and where they live.
        public string Name { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }

        // We use double here because usage usually has decimals (like 450.5).
        public double MonthlyUsage { get; set; }

        // The Constructor: This is the setup phase. 
        // When we create a 'new Resident', we pass all the info through here 
        // to make sure the object actually has data in it.
        public Resident(string name, string address, string account, double usage)
        {
            // We take the info from the brackets and "assign" it to the properties above.
            Name = name;
            Address = address;
            AccountNumber = account;
            MonthlyUsage = usage;
        }
    }
}