namespace TrpoLab
{
    class Customer : Person
    {
        public bool IsRegular { get; set; }
        public double Discount { get; set; }
        public string Phone { get; set; }

        public Customer(string lastName = "", string firstName = "",
            string middleName = "", bool isRegular = false,
            double discount = 0, string phone = "")
            : base(lastName, firstName, middleName)
        {
            IsRegular = isRegular;
            Discount = discount;
            Phone = phone;
        }

        public string Info()
        {
            return Phone + ", скидка: " + Discount + "%";
        }
    }
}