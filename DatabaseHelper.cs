using System;
using System.Collections.Generic;
using Npgsql;

namespace FlowerShop
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper(string host, string database, string username, string password)
        {
            connectionString = $"Host={host};Database={database};Username={username};Password={password}";
        }

        public void CreateTables()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();

                    string createFlowersTable = @"
                        CREATE TABLE IF NOT EXISTS Flowers (
                            Id SERIAL PRIMARY KEY,
                            Name VARCHAR(100) NOT NULL,
                            Color VARCHAR(50) NOT NULL,
                            Price DECIMAL(10,2) NOT NULL,
                            Season VARCHAR(50) DEFAULT 'Всесезонный'
                        )";

                    string createBouquetsTable = @"
                        CREATE TABLE IF NOT EXISTS Bouquets (
                            Id SERIAL PRIMARY KEY,
                            Name VARCHAR(100) NOT NULL,
                            WrappingType VARCHAR(100) NOT NULL,
                            Price DECIMAL(10,2) NOT NULL,
                            FlowerCount INTEGER DEFAULT 1
                        )";

                    using (var cmd = new NpgsqlCommand(createFlowersTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = new NpgsqlCommand(createBouquetsTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания таблиц: {ex.Message}");
            }
        }

        public void AddFlower(Flower flower)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Flowers (Name, Color, Price, Season) 
                                     VALUES (@Name, @Color, @Price, @Season) 
                                     RETURNING Id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", flower.Name);
                        cmd.Parameters.AddWithValue("@Color", flower.Color);
                        cmd.Parameters.AddWithValue("@Price", flower.Price);
                        cmd.Parameters.AddWithValue("@Season", flower.Season);

                        flower.Id = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка добавления цветка: {ex.Message}");
            }
        }

        public List<Flower> GetAllFlowers()
        {
            List<Flower> flowers = new List<Flower>();

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Flowers";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Flower flower = new Flower(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetDouble(3)
                            );
                            flower.Season = reader.GetString(4);
                            flowers.Add(flower);
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения цветов: {ex.Message}");
            }

            return flowers;
        }

        public void UpdateFlower(Flower flower)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Flowers SET Name=@Name, Color=@Color, Price=@Price, 
                                    Season=@Season WHERE Id=@Id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", flower.Id);
                        cmd.Parameters.AddWithValue("@Name", flower.Name);
                        cmd.Parameters.AddWithValue("@Color", flower.Color);
                        cmd.Parameters.AddWithValue("@Price", flower.Price);
                        cmd.Parameters.AddWithValue("@Season", flower.Season);

                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка обновления цветка: {ex.Message}");
            }
        }

        public void DeleteFlower(int id)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Flowers WHERE Id=@Id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления цветка: {ex.Message}");
            }
        }

        public void AddBouquet(Bouquet bouquet)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Bouquets (Name, WrappingType, Price, FlowerCount) 
                                     VALUES (@Name, @WrappingType, @Price, @FlowerCount) 
                                     RETURNING Id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", bouquet.Name);
                        cmd.Parameters.AddWithValue("@WrappingType", bouquet.WrappingType);
                        cmd.Parameters.AddWithValue("@Price", bouquet.Price);
                        cmd.Parameters.AddWithValue("@FlowerCount", bouquet.FlowerCount);

                        bouquet.Id = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка добавления букета: {ex.Message}");
            }
        }

        public List<Bouquet> GetAllBouquets()
        {
            List<Bouquet> bouquets = new List<Bouquet>();

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Bouquets";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Bouquet bouquet = new Bouquet(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetDouble(3),
                                reader.GetInt32(4)
                            );
                            bouquets.Add(bouquet);
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения букетов: {ex.Message}");
            }

            return bouquets;
        }

        public void UpdateBouquet(Bouquet bouquet)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Bouquets SET Name=@Name, WrappingType=@WrappingType, 
                                    Price=@Price, FlowerCount=@FlowerCount WHERE Id=@Id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", bouquet.Id);
                        cmd.Parameters.AddWithValue("@Name", bouquet.Name);
                        cmd.Parameters.AddWithValue("@WrappingType", bouquet.WrappingType);
                        cmd.Parameters.AddWithValue("@Price", bouquet.Price);
                        cmd.Parameters.AddWithValue("@FlowerCount", bouquet.FlowerCount);

                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка обновления букета: {ex.Message}");
            }
        }

        public void DeleteBouquet(int id)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Bouquets WHERE Id=@Id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления букета: {ex.Message}");
            }
        }
    }
}