using System;
using System.Collections.Generic;

namespace TrpoLab
{
    class TravelAgency
    {
        protected string AgencyName;
        protected TravelAgent Agent;
        protected List<Tour> Tours;

        public TravelAgency(string agencyName = "", TravelAgent agent = null)
        {
            AgencyName = agencyName;
            Agent = agent;
            Tours = new List<Tour>();
        }

        public void PayTour(Customer customer, Tour tour)
        {
            tour.Customer = customer;
        }

        public void Add(Tour tour)
        {
            Tours.Add(tour);
        }

        public void Erase(int item)
        {
            Tours.RemoveAt(item - 1);
        }

        public void Clear()
        {
            Tours.Clear();
        }

        public int GetCount()
        {
            return Tours.Count;
        }

        public void Print()
        {
            if (Tours.Count > 0)
            {
                int index = 1;
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("Турагентство: " + AgencyName);
                Console.WriteLine("Турагент: " + Agent.About());
                Console.WriteLine("№ п/п | ФИО заказчика (телефон, скидка) | Тур (тип, статус) | Итоговая цена");
                foreach (Tour tour in Tours)
                {
                    Console.WriteLine(index + " | " + tour.Print());
                    index++;
                }
                Console.WriteLine("--------------------------------------------------");
            }
            else
            {
                Console.WriteLine("Список оформленных туров пуст!");
            }
        }
    }
}