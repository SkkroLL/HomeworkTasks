using System;
using Microsoft.Data.SqlClient;


namespace AdoNet
{
    class Program
    {
        static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Vegetables&Fruits;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

        static void Main()
        {
            try
            {
                // Заполняем таблицу данными
                FillTableWithData();

                // Выполняем запросы
                Console.WriteLine("=== Вся информация из таблицы ===");
                DisplayAllInfo();

                Console.WriteLine("\n=== Все названия овощей и фруктов ===");
                DisplayAllNames();

                Console.WriteLine("\n=== Все цвета ===");
                DisplayAllColors();

                Console.WriteLine("\n=== Статистика по калорийности ===");
                DisplayCaloriesStats();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void FillTableWithData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Очищаем таблицу перед заполнением
                string clearTable = "DELETE FROM InfoTable";
                new SqlCommand(clearTable, connection).ExecuteNonQuery();

                // Данные для вставки
                string[] insertCommands = {
                "INSERT INTO InfoTable (name, type, color, calories) VALUES ('Apple', 'fruit', 'red', 52.5)",
                "INSERT INTO InfoTable (name, type, color, calories) VALUES ('Banana', 'fruit', 'yellow', 89.0)",
                "INSERT INTO InfoTable (name, type, color, calories) VALUES ('Orange', 'fruit', 'orange', 47.2)",
                "INSERT INTO InfoTable (name, type, color, calories) VALUES ('Carrot', 'vegetable', 'orange', 41.3)",
                "INSERT INTO InfoTable (name, type, color, calories) VALUES ('Tomato', 'vegetable', 'red', 18.7)",
                "INSERT INTO InfoTable (name, type, color, calories) VALUES ('Cucumber', 'vegetable', 'green', 15.9)",
                "INSERT INTO InfoTable (name, type, color, calories) VALUES ('Grape', 'fruit', 'purple', 69.4)",
                "INSERT INTO InfoTable (name, type, color, calories) VALUES ('Blueberry', 'fruit', 'blue', 57.8)"
            };

                foreach (string commandText in insertCommands)
                {
                    new SqlCommand(commandText, connection).ExecuteNonQuery();
                }

                Console.WriteLine("Таблица успешно заполнена данными!");
            }
        }

        static void DisplayAllInfo()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM InfoTable";
                SqlCommand command = new SqlCommand(query, connection);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["Id"]}, Название: {reader["name"]}, Тип: {reader["type"]}, Цвет: {reader["color"]}, Калории: {reader["calories"]}");
                    }
                }
            }
        }

        static void DisplayAllNames()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT name FROM InfoTable";
                SqlCommand command = new SqlCommand(query, connection);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["name"]);
                    }
                }
            }
        }

        static void DisplayAllColors()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT DISTINCT color FROM InfoTable";
                SqlCommand command = new SqlCommand(query, connection);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["color"]);
                    }
                }
            }
        }

        static void DisplayCaloriesStats()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string maxQuery = "SELECT MAX(calories) as MaxCalories FROM InfoTable";
                string minQuery = "SELECT MIN(calories) as MinCalories FROM InfoTable";
                string avgQuery = "SELECT AVG(calories) as AvgCalories FROM InfoTable";

                // Максимальная калорийность
                SqlCommand command = new SqlCommand(maxQuery, connection);
                float maxCalories = Convert.ToSingle(command.ExecuteScalar());
                Console.WriteLine($"Максимальная калорийность: {maxCalories}");

                // Минимальная калорийность
                command = new SqlCommand(minQuery, connection);
                float minCalories = Convert.ToSingle(command.ExecuteScalar());
                Console.WriteLine($"Минимальная калорийность: {minCalories}");

                // Средняя калорийность
                command = new SqlCommand(avgQuery, connection);
                float avgCalories = Convert.ToSingle(command.ExecuteScalar());
                Console.WriteLine($"Средняя калорийность: {avgCalories:F2}");
            }

        }


    }
}