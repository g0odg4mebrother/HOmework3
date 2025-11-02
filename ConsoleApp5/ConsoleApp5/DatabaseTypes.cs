using System.Collections.Generic;
using System.Threading.Tasks;

namespace FruitsVegetablesApp
{
    public interface IDatabaseProvider
    {
        string ConnectionString { get; set; }
        string DatabaseType { get; }

        Task<bool> TestConnectionAsync();
        Task<List<Product>> GetAllProductsAsync();
        Task<List<string>> GetAllNamesAsync();
        Task<List<string>> GetAllColorsAsync();
        Task<CaloriesStats> GetCaloriesStatsAsync();
        Task<CountStats> GetCountStatsAsync();
        Task<int> GetCountByColorAsync(string color);
        Task<List<Product>> GetProductsBelowCaloriesAsync(int maxCalories);
        Task<List<Product>> GetProductsAboveCaloriesAsync(int minCalories);
        Task<List<Product>> GetProductsInCaloriesRangeAsync(int minCalories, int maxCalories);
        Task<List<Product>> GetYellowRedProductsAsync();

        Task<int> AddProductAsync(Product product);
        Task<int> UpdateProductAsync(Product product);
        Task<int> DeleteProductAsync(int id);
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Color { get; set; }
        public int Calories { get; set; }
    }

    public class CaloriesStats
    {
        public int MaxCalories { get; set; }
        public int MinCalories { get; set; }
        public double AvgCalories { get; set; }
    }

    public class CountStats
    {
        public int VegetablesCount { get; set; }
        public int FruitsCount { get; set; }
        public Dictionary<string, int> ColorCounts { get; set; } = new Dictionary<string, int>();
    }

    public enum DatabaseType
    {
        SqlServer,
        Sqlite
    }
}