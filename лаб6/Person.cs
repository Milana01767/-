namespace TrpoLab
{
    class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }

        public Person() { }

        public Person(string lastName, string firstName, string middleName)
        {
            FirstName = firstName;
            LastName = lastName;
            MiddleName = middleName;
        }

        public string GetFIO()
        {
            return LastName + " " + FirstName + " " + MiddleName;
        }
    }
}