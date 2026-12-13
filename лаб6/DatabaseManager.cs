using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace TrpoLab
{
    class DatabaseManager
    {
        private readonly string _connectionString = "Data Source=travel_agency.db";

        public DatabaseManager()
        {
            CreateTables();
        }

        private void CreateTables()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Tours (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Type TEXT NOT NULL,
                        Price REAL NOT NULL,
                        IsHot INTEGER NOT NULL,
                        CustomerLastName TEXT,
                        CustomerFirstName TEXT,
                        CustomerMiddleName TEXT,
                        IsRegular INTEGER,
                        Discount REAL,
                        Phone TEXT
                    );";
                command.ExecuteNonQuery();
            }
        }
        public void SaveTour(Tour tour)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Tours (Title, Type, Price, IsHot, CustomerLastName, CustomerFirstName, CustomerMiddleName, IsRegular, Discount, Phone)
                    VALUES ($title, $type, $price, $isHot, $lastName, $firstName, $middleName, $isRegular, $discount, $phone);";

                command.Parameters.AddWithValue("$title", tour.Title);
                command.Parameters.AddWithValue("$type", tour.Type);
                command.Parameters.AddWithValue("$price", tour.Price);
                command.Parameters.AddWithValue("$isHot", tour.IsHot ? 1 : 0);
                command.Parameters.AddWithValue("$lastName", tour.Customer?.LastName ?? "");
                command.Parameters.AddWithValue("$firstName", tour.Customer?.FirstName ?? "");
                command.Parameters.AddWithValue("$middleName", tour.Customer?.MiddleName ?? "");
                command.Parameters.AddWithValue("$isRegular", (tour.Customer?.IsRegular ?? false) ? 1 : 0);
                command.Parameters.AddWithValue("$discount", tour.Customer?.Discount ?? 0);
                command.Parameters.AddWithValue("$phone", tour.Customer?.Phone ?? "");

                command.ExecuteNonQuery();
            }
        }
        public List<Tour> LoadTours()
        {
            var tours = new List<Tour>();
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Title, Type, Price, IsHot, CustomerLastName, CustomerFirstName, CustomerMiddleName, IsRegular, Discount, Phone FROM Tours;";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var customer = new Customer(
                            lastName: reader.GetString(4),
                            firstName: reader.GetString(5),
                            middleName: reader.GetString(6),
                            isRegular: reader.GetInt32(7) == 1,
                            discount: reader.GetDouble(8),
                            phone: reader.GetString(9)
                        );

                        var tour = new Tour(
                            title: reader.GetString(0),
                            type: reader.GetString(1),
                            price: reader.GetDouble(2),
                            isHot: reader.GetInt32(3) == 1,
                            customer: customer
                        );

                        tours.Add(tour);
                    }
                }
            }
            return tours;
        }

        public void ClearDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Tours;";
                command.ExecuteNonQuery();
            }
        }
    }
}
