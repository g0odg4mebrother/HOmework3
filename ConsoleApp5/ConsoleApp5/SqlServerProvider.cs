using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace FruitsVegetablesApp
{
    public class SqlServerProvider : IDatabaseProvider
    {
        public string ConnectionString { get; set; }
        public string DatabaseType => "SQL Server";

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand("SELECT * FROM Products ORDER BY Type, Name", connection);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            products.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Type = reader.GetString(2),
                                Color = reader.GetString(3),
                                Calories = reader.GetInt32(4)
                            });
                        }
                    }
                }
                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении продуктов: {ex.Message}");
                return products;
            }
        }

        public async Task<List<string>> GetAllNamesAsync()
        {
            var names = new List<string>();
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand("SELECT Name FROM Products ORDER BY Name", connection);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            names.Add(reader.GetString(0));
                        }
                    }
                }
                return names;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении названий: {ex.Message}");
                return names;
            }
        }

        public async Task<List<string>> GetAllColorsAsync()
        {
            var colors = new List<string>();
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand("SELECT DISTINCT Color FROM Products ORDER BY Color", connection);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            colors.Add(reader.GetString(0));
                        }
                    }
                }
                return colors;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении цветов: {ex.Message}");
                return colors;
            }
        }

        public async Task<CaloriesStats> GetCaloriesStatsAsync()
        {
            var stats = new CaloriesStats();
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();

                    var maxCommand = new SqlCommand("SELECT MAX(Calories) FROM Products", connection);
                    var maxResult = await maxCommand.ExecuteScalarAsync();
                    stats.MaxCalories = maxResult != DBNull.Value ? Convert.ToInt32(maxResult) : 0;

                    var minCommand = new SqlCommand("SELECT MIN(Calories) FROM Products", connection);
                    var minResult = await minCommand.ExecuteScalarAsync();
                    stats.MinCalories = minResult != DBNull.Value ? Convert.ToInt32(minResult) : 0;

                    var avgCommand = new SqlCommand("SELECT AVG(Calories) FROM Products", connection);
                    var avgResult = await avgCommand.ExecuteScalarAsync();
                    stats.AvgCalories = avgResult != DBNull.Value ? Convert.ToDouble(avgResult) : 0;
                }
                return stats;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении статистики: {ex.Message}");
                return stats;
            }
        }

        public async Task<CountStats> GetCountStatsAsync()
        {
            var stats = new CountStats();
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();

                    var vegCommand = new SqlCommand("SELECT COUNT(*) FROM Products WHERE Type = 'овощ'", connection);
                    var vegResult = await vegCommand.ExecuteScalarAsync();
                    stats.VegetablesCount = vegResult != DBNull.Value ? Convert.ToInt32(vegResult) : 0;

                    var fruitCommand = new SqlCommand("SELECT COUNT(*) FROM Products WHERE Type = 'фрукт'", connection);
                    var fruitResult = await fruitCommand.ExecuteScalarAsync();
                    stats.FruitsCount = fruitResult != DBNull.Value ? Convert.ToInt32(fruitResult) : 0;

                    var colorCommand = new SqlCommand("SELECT Color, COUNT(*) as Count FROM Products GROUP BY Color ORDER BY Count DESC", connection);
                    using (var reader = await colorCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            stats.ColorCounts.Add(reader.GetString(0), reader.GetInt32(1));
                        }
                    }
                }
                return stats;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении статистики количества: {ex.Message}");
                return stats;
            }
        }

        public async Task<int> GetCountByColorAsync(string color)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand("SELECT COUNT(*) FROM Products WHERE Color = @Color", connection);
                    command.Parameters.AddWithValue("@Color", color);

                    var result = await command.ExecuteScalarAsync();
                    return result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при подсчете по цвету: {ex.Message}");
                return 0;
            }
        }

        public async Task<List<Product>> GetProductsBelowCaloriesAsync(int maxCalories)
        {
            return await GetProductsByCaloriesQueryAsync(
                "SELECT Id, Name, Type, Color, Calories FROM Products WHERE Calories < @Calories ORDER BY Calories",
                maxCalories
            );
        }

        public async Task<List<Product>> GetProductsAboveCaloriesAsync(int minCalories)
        {
            return await GetProductsByCaloriesQueryAsync(
                "SELECT Id, Name, Type, Color, Calories FROM Products WHERE Calories > @Calories ORDER BY Calories DESC",
                minCalories
            );
        }

        public async Task<List<Product>> GetProductsInCaloriesRangeAsync(int minCalories, int maxCalories)
        {
            var products = new List<Product>();
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        "SELECT Id, Name, Type, Color, Calories FROM Products WHERE Calories BETWEEN @MinCalories AND @MaxCalories ORDER BY Calories",
                        connection);
                    command.Parameters.AddWithValue("@MinCalories", minCalories);
                    command.Parameters.AddWithValue("@MaxCalories", maxCalories);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            products.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Type = reader.GetString(2),
                                Color = reader.GetString(3),
                                Calories = reader.GetInt32(4)
                            });
                        }
                    }
                }
                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при фильтрации по калориям: {ex.Message}");
                return products;
            }
        }

        public async Task<List<Product>> GetYellowRedProductsAsync()
        {
            var products = new List<Product>();
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        "SELECT Id, Name, Type, Color, Calories FROM Products WHERE Color IN ('желтый', 'красный') ORDER BY Color, Name",
                        connection);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            products.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Type = reader.GetString(2),
                                Color = reader.GetString(3),
                                Calories = reader.GetInt32(4)
                            });
                        }
                    }
                }
                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении желтых/красных продуктов: {ex.Message}");
                return products;
            }
        }

        private async Task<List<Product>> GetProductsByCaloriesQueryAsync(string query, int calories)
        {
            var products = new List<Product>();
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Calories", calories);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            products.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Type = reader.GetString(2),
                                Color = reader.GetString(3),
                                Calories = reader.GetInt32(4)
                            });
                        }
                    }
                }
                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при фильтрации по калориям: {ex.Message}");
                return products;
            }
        }

        public async Task<int> AddProductAsync(Product product)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        "INSERT INTO Products (Name, Type, Color, Calories) VALUES (@Name, @Type, @Color, @Calories)",
                        connection);

                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Type", product.Type);
                    command.Parameters.AddWithValue("@Color", product.Color);
                    command.Parameters.AddWithValue("@Calories", product.Calories);

                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении продукта: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateProductAsync(Product product)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        "UPDATE Products SET Name = @Name, Type = @Type, Color = @Color, Calories = @Calories WHERE Id = @Id",
                        connection);

                    command.Parameters.AddWithValue("@Id", product.Id);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Type", product.Type);
                    command.Parameters.AddWithValue("@Color", product.Color);
                    command.Parameters.AddWithValue("@Calories", product.Calories);

                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении продукта: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> DeleteProductAsync(int id)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand("DELETE FROM Products WHERE Id = @Id", connection);
                    command.Parameters.AddWithValue("@Id", id);

                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении продукта: {ex.Message}");
                return 0;
            }
        }
    }
}