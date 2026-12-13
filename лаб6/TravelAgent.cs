namespace TrpoLab
{
    class TravelAgent : Person
    {
        public string Position { get; set; }

        public TravelAgent(string lastName = "", string firstName = "",
            string middleName = "", string position = "")
            : base(lastName, firstName, middleName)
        {
            Position = position;
        }

        public void SetHotTour(Tour tour, bool isHot)
        {
            tour.IsHot = isHot;
        }

        public void SetDiscount(Customer customer, double discount)
        {
            if (customer.IsRegular)
            {
                customer.Discount = discount;
            }
        }

        public string About()
        {
            return GetFIO() + ", должность: " + Position;
        }
    }
}