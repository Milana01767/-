namespace TrpoLab
{
    class Tour
    {
        public string Title { get; set; }
        public string Type { get; set; }
        public double Price { get; set; }
        public bool IsHot { get; set; }
        public Customer Customer { get; set; }

        public Tour(string title = "", string type = "",
            double price = 0, bool isHot = false, Customer customer = null)
        {
            Title = title;
            Type = type;
            Price = price;
            IsHot = isHot;
            Customer = customer;
        }

        public string Print()
        {
            string hotStatus = IsHot ? "Горящий" : "Обычный";

            if (Customer == null)
            {
                return "Клиент не назначен | " + Title + " (" + Type + ", " + hotStatus + ") | " + Price + " руб.";
            }

            double finalPrice = Price - (Price * Customer.Discount / 100);
            return Customer.GetFIO() + " (" + Customer.Info() + ") | "
                + Title + " (" + Type + ", " + hotStatus + ") | " + finalPrice + " руб.";
        }
    }
}