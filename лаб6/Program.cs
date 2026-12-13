using System;

namespace TrpoLab
{
    class Program
    {
        static void Main(string[] args)
        {
            DatabaseManager db = new DatabaseManager();
            TravelAgency agency = null;
            TravelAgent agent = null;
            Customer customer = null;
            Tour tour = null;
            byte selectItem = 0;
            string tmpStr = "";
            double tmpValDouble = 0;
            byte tmpValByte = 0;
            int delItem = 0;
            bool correctInput = false;

            while (selectItem != 5)
            {
                Console.Clear();
                Console.WriteLine("Приложение для управления турагентством\r\n");
                switch (selectItem)
                {
                    case 0:
                        Console.WriteLine("Выберите действие для совершения операции:");
                        if (agency == null)
                        {
                            Console.WriteLine("1 - Открыть смену турагента");
                        }
                        else
                        {
                            Console.WriteLine("1 - Очистить список туров");
                        }
                        Console.WriteLine("2 - Оформить и оплатить тур");
                        Console.WriteLine("3 - Удалить тур из списка");
                        Console.WriteLine("4 - Отобразить список туров");
                        Console.WriteLine("5 - Выход");
                        tmpStr = Console.ReadLine();
                        correctInput = byte.TryParse(tmpStr, out selectItem);
                        if (selectItem > 5 || !correctInput)
                        {
                            Console.WriteLine("Ошибка ввода!\r\n\r\nНажмите \"Ввод\" для продолжения");
                            Console.ReadLine();
                            selectItem = 0;
                        }
                        break;

                    case 1:
                        if (agency == null)
                        {
                            agent = new TravelAgent();
                            Console.Write("Введите фамилию турагента: ");
                            tmpStr = Console.ReadLine();
                            agent.LastName = tmpStr;
                            Console.Write("Введите имя турагента: ");
                            tmpStr = Console.ReadLine();
                            agent.FirstName = tmpStr;
                            Console.Write("Введите отчество турагента: ");
                            tmpStr = Console.ReadLine();
                            agent.MiddleName = tmpStr;
                            Console.Write("Введите должность турагента: ");
                            tmpStr = Console.ReadLine();
                            agent.Position = tmpStr;
                            Console.Write("Введите название турагентства: ");
                            tmpStr = Console.ReadLine();
                            agency = new TravelAgency(tmpStr, agent);

                            foreach (var savedTour in db.LoadTours())
                            {
                                agency.Add(savedTour);
                            }

                            Console.Write("Смена открыта! Данные из БД загружены.\r\n\r\nНажмите \"Ввод\" для продолжения");
                        }
                        else
                        {
                            agency.Clear();
                            db.ClearDatabase();
                            Console.Write("Список туров и БД очищены!\r\n\r\nНажмите \"Ввод\" для продолжения");
                        }
                        Console.ReadLine();
                        selectItem = 0;
                        break;
                    case 2:
                        if (agency != null)
                        {
                            customer = new Customer();
                            Console.Write("Введите фамилию заказчика: ");
                            tmpStr = Console.ReadLine();
                            customer.LastName = tmpStr;
                            Console.Write("Введите имя заказчика: ");
                            tmpStr = Console.ReadLine();
                            customer.FirstName = tmpStr;
                            Console.Write("Введите отчество заказчика: ");
                            tmpStr = Console.ReadLine();
                            customer.MiddleName = tmpStr;
                            Console.Write("Введите телефон заказчика: ");
                            tmpStr = Console.ReadLine();
                            customer.Phone = tmpStr;

                            do
                            {
                                Console.Write("Постоянный клиент? (1 - Да, 0 - Нет): ");
                                tmpStr = Console.ReadLine();
                                correctInput = byte.TryParse(tmpStr, out tmpValByte);
                                if (!correctInput || (tmpValByte != 0 && tmpValByte != 1))
                                {
                                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                                    correctInput = false;
                                }
                                else
                                {
                                    customer.IsRegular = (tmpValByte == 1);
                                }
                            } while (!correctInput);

                            if (customer.IsRegular)
                            {
                                do
                                {
                                    Console.Write("Введите размер скидки (%): ");
                                    tmpStr = Console.ReadLine();
                                    correctInput = double.TryParse(tmpStr, out tmpValDouble);
                                    if (!correctInput || tmpValDouble < 0 || tmpValDouble > 100)
                                    {
                                        Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                                        correctInput = false;
                                    }
                                    else
                                    {
                                        agent.SetDiscount(customer, tmpValDouble);
                                    }
                                } while (!correctInput);
                            }

                            tour = new Tour();
                            Console.Write("Введите название тура: ");
                            tmpStr = Console.ReadLine();
                            tour.Title = tmpStr;

                            do
                            {
                                Console.Write("Выберите тип тура (1 - отдых, 2 - экскурсия, 3 - шоппинг): ");
                                tmpStr = Console.ReadLine();
                                correctInput = byte.TryParse(tmpStr, out tmpValByte);
                                if (!correctInput || tmpValByte < 1 || tmpValByte > 3)
                                {
                                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                                    correctInput = false;
                                }
                                else
                                {
                                    if (tmpValByte == 1) tour.Type = "отдых";
                                    if (tmpValByte == 2) tour.Type = "экскурсия";
                                    if (tmpValByte == 3) tour.Type = "шоппинг";
                                }
                            } while (!correctInput);
                            do
                            {
                                Console.Write("Введите стоимость тура: ");
                                tmpStr = Console.ReadLine();
                                correctInput = double.TryParse(tmpStr, out tmpValDouble);
                                if (!correctInput || tmpValDouble <= 0)
                                {
                                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                                    correctInput = false;
                                }
                                else
                                {
                                    tour.Price = tmpValDouble;
                                }
                            } while (!correctInput);

                            do
                            {
                                Console.Write("Тур является горящим? (1 - Да, 0 - Нет): ");
                                tmpStr = Console.ReadLine();
                                correctInput = byte.TryParse(tmpStr, out tmpValByte);
                                if (!correctInput || (tmpValByte != 0 && tmpValByte != 1))
                                {
                                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                                    correctInput = false;
                                }
                                else
                                {
                                    agent.SetHotTour(tour, tmpValByte == 1);
                                }
                            } while (!correctInput);

                            agency.PayTour(customer, tour);
                            agency.Add(tour);
                            db.SaveTour(tour);
                            Console.Write("Тур оформлен и оплачен!\r\n\r\nНажмите \"Ввод\" для продолжения");
                        }
                        else
                        {
                            Console.Write("Сначала откройте смену турагента!\r\n\r\nНажмите \"Ввод\" для продолжения");
                        }
                        Console.ReadLine();
                        selectItem = 0;
                        break;

                    case 3:
                        if (agency != null && agency.GetCount() > 0)
                        {
                            agency.Print();
                            do
                            {
                                Console.Write("Введите номер удаляемой записи: ");
                                tmpStr = Console.ReadLine();
                                correctInput = int.TryParse(tmpStr, out delItem);
                                if (!correctInput || delItem < 1 || delItem > agency.GetCount())
                                {
                                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                                    correctInput = false;
                                }
                                else
                                {
                                    agency.Erase(delItem);
                                    Console.Write("Запись удалена!\r\n\r\nНажмите \"Ввод\" для продолжения");
                                }
                            } while (!correctInput);
                        }
                        else
                        {
                            Console.Write("Список туров пуст или смена не открыта!\r\n\r\nНажмите \"Ввод\" для продолжения");
                        }
                        Console.ReadLine();
                        selectItem = 0;
                        break;

                    case 4:
                        if (agency != null)
                        {
                            agency.Print();
                        }
                        else
                        {
                            Console.WriteLine("Сначала откройте смену турагента!");
                        }
                        Console.Write("\r\nНажмите \"Ввод\" для продолжения");
                        Console.ReadLine();
                        selectItem = 0;
                        break;

                    default:
                        selectItem = 0;
                        break;
                }
            }
        }
    }
}
