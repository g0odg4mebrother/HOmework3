using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace FruitsVegetablesApp
{
    class Program
    {
        private static IDatabaseProvider _currentProvider;
        private static DatabaseType _currentDatabaseType = DatabaseType.SqlServer;

        static async Task Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Инициализация провайдера по умолчанию
            _currentProvider = DatabaseProviderFactory.CreateProvider(_currentDatabaseType);

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== БАЗА ДАННЫХ 'ОВОЩИ И ФРУКТЫ' ({_currentProvider.DatabaseType}) ===");
                Console.WriteLine("1 - Подключиться к базе данных");
                Console.WriteLine("2 - Сменить СУБД");
                Console.WriteLine("3 - Вся информация");
                Console.WriteLine("4 - Все названия");
                Console.WriteLine("5 - Все цвета");
                Console.WriteLine("6 - Статистика по калорийности");
                Console.WriteLine("7 - Количество овощей и фруктов");
                Console.WriteLine("8 - Фильтры по цвету и калорийности");
                Console.WriteLine("9 - Управление данными (добавить/обновить/удалить)");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбор: ");

                var choice = Console.ReadLine();
                await ProcessChoice(choice);
            }
        }

        static async Task ProcessChoice(string choice)
        {
            switch (choice)
            {
                case "1": await TestConnectionAsync(); break;
                case "2": await ChangeDatabaseAsync(); break;
                case "3": await ShowAllProductsAsync(); break;
                case "4": await ShowAllNamesAsync(); break;
                case "5": await ShowAllColorsAsync(); break;
                case "6": await ShowCaloriesStatsAsync(); break;
                case "7": await ShowCountsAsync(); break;
                case "8": await ShowFiltersMenuAsync(); break;
                case "9": await ShowDataManagementMenuAsync(); break;
                case "0": Environment.Exit(0); break;
                default: Console.WriteLine("Неверный выбор!"); break;
            }

            if (choice != "0")
            {
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static async Task TestConnectionAsync()
        {
            Console.WriteLine("\n=== ПОДКЛЮЧЕНИЕ К БАЗЕ ДАННЫХ ===");
            var stopwatch = Stopwatch.StartNew();

            bool isConnected = await _currentProvider.TestConnectionAsync();
            stopwatch.Stop();

            Console.WriteLine(isConnected ? " Успешное подключение к базе данных!" : " Ошибка подключения!");
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ChangeDatabaseAsync()
        {
            Console.WriteLine("\n=== СМЕНА СУБД ===");
            Console.WriteLine("1 - SQL Server");
            Console.WriteLine("2 - SQLite");
            Console.Write("Выбор: ");

            var choice = Console.ReadLine();
            var newDbType = choice switch
            {
                "1" => DatabaseType.SqlServer,
                "2" => DatabaseType.Sqlite,
                _ => _currentDatabaseType
            };

            if (newDbType != _currentDatabaseType)
            {
                _currentDatabaseType = newDbType;
                _currentProvider = DatabaseProviderFactory.CreateProvider(_currentDatabaseType);
                Console.WriteLine($" СУБД изменена на: {_currentProvider.DatabaseType}");
                await TestConnectionAsync();
            }
        }

        static async Task ShowAllProductsAsync()
        {
            Console.WriteLine("\n=== ВСЯ ИНФОРМАЦИЯ ===");
            var stopwatch = Stopwatch.StartNew();

            var products = await _currentProvider.GetAllProductsAsync();
            stopwatch.Stop();

            if (products.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
            }
            else
            {
                Console.WriteLine("ID\tНазвание\t\tТип\t\tЦвет\t\tКалории");
                Console.WriteLine(new string('-', 70));
                foreach (var product in products)
                {
                    Console.WriteLine($"{product.Id}\t{product.Name,-15}\t{product.Type,-10}\t{product.Color,-10}\t{product.Calories} ккал");
                }
                Console.WriteLine($"\nВсего записей: {products.Count}");
            }
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ShowAllNamesAsync()
        {
            Console.WriteLine("\n=== ВСЕ НАЗВАНИЯ ===");
            var stopwatch = Stopwatch.StartNew();

            var names = await _currentProvider.GetAllNamesAsync();
            stopwatch.Stop();

            if (names.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
            }
            else
            {
                foreach (var name in names)
                {
                    Console.WriteLine($"• {name}");
                }
                Console.WriteLine($"\nВсего: {names.Count} наименований");
            }
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ShowAllColorsAsync()
        {
            Console.WriteLine("\n=== ВСЕ ЦВЕТА ===");
            var stopwatch = Stopwatch.StartNew();

            var colors = await _currentProvider.GetAllColorsAsync();
            stopwatch.Stop();

            if (colors.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
            }
            else
            {
                foreach (var color in colors)
                {
                    Console.WriteLine($"• {color}");
                }
                Console.WriteLine($"\nВсего: {colors.Count} различных цветов");
            }
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ShowCaloriesStatsAsync()
        {
            Console.WriteLine("\n=== СТАТИСТИКА ПО КАЛОРИЙНОСТИ ===");
            var stopwatch = Stopwatch.StartNew();

            var stats = await _currentProvider.GetCaloriesStatsAsync();
            stopwatch.Stop();

            Console.WriteLine($" Максимальная калорийность: {stats.MaxCalories} ккал");
            Console.WriteLine($" Минимальная калорийность: {stats.MinCalories} ккал");
            Console.WriteLine($" Средняя калорийность: {stats.AvgCalories:F1} ккал");
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ShowCountsAsync()
        {
            Console.WriteLine("\n=== КОЛИЧЕСТВО ===");
            var stopwatch = Stopwatch.StartNew();

            var stats = await _currentProvider.GetCountStatsAsync();
            stopwatch.Stop();

            Console.WriteLine($" Количество овощей: {stats.VegetablesCount}");
            Console.WriteLine($" Количество фруктов: {stats.FruitsCount}");

            if (stats.ColorCounts.Count > 0)
            {
                Console.WriteLine("\nКоличество по цветам:");
                foreach (var colorCount in stats.ColorCounts)
                {
                    Console.WriteLine($"• {colorCount.Key}: {colorCount.Value} шт");
                }
            }
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ShowFiltersMenuAsync()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ФИЛЬТРЫ И ПОИСК ===");
                Console.WriteLine("1 - Количество продуктов заданного цвета");
                Console.WriteLine("2 - Продукты с калорийностью ниже указанной");
                Console.WriteLine("3 - Продукты с калорийностью выше указанной");
                Console.WriteLine("4 - Продукты с калорийностью в диапазоне");
                Console.WriteLine("5 - Желтые или красные продукты");
                Console.WriteLine("0 - Назад");
                Console.Write("Выбор: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": await ShowCountByColorAsync(); break;
                    case "2": await ShowProductsBelowCaloriesAsync(); break;
                    case "3": await ShowProductsAboveCaloriesAsync(); break;
                    case "4": await ShowProductsInCaloriesRangeAsync(); break;
                    case "5": await ShowYellowRedProductsAsync(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        static async Task ShowCountByColorAsync()
        {
            Console.Write("Введите цвет: ");
            string color = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(color))
            {
                Console.WriteLine("Цвет не может быть пустым!");
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            int count = await _currentProvider.GetCountByColorAsync(color);
            stopwatch.Stop();

            Console.WriteLine($"\nКоличество продуктов цвета '{color}': {count} шт");
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ShowProductsBelowCaloriesAsync()
        {
            Console.Write("Введите максимальную калорийность: ");
            if (int.TryParse(Console.ReadLine(), out int maxCalories))
            {
                var stopwatch = Stopwatch.StartNew();
                var products = await _currentProvider.GetProductsBelowCaloriesAsync(maxCalories);
                stopwatch.Stop();

                Console.WriteLine($"\nПродукты с калорийностью ниже {maxCalories} ккал:");
                if (products.Count == 0)
                {
                    Console.WriteLine("Нет данных для отображения.");
                }
                else
                {
                    foreach (var product in products)
                    {
                        Console.WriteLine($"• {product.Name} ({product.Type}, {product.Color}) - {product.Calories} ккал");
                    }
                }
                Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
            }
            else
            {
                Console.WriteLine("Некорректное значение!");
            }
        }

        static async Task ShowProductsAboveCaloriesAsync()
        {
            Console.Write("Введите минимальную калорийность: ");
            if (int.TryParse(Console.ReadLine(), out int minCalories))
            {
                var stopwatch = Stopwatch.StartNew();
                var products = await _currentProvider.GetProductsAboveCaloriesAsync(minCalories);
                stopwatch.Stop();

                Console.WriteLine($"\nПродукты с калорийностью выше {minCalories} ккал:");
                if (products.Count == 0)
                {
                    Console.WriteLine("Нет данных для отображения.");
                }
                else
                {
                    foreach (var product in products)
                    {
                        Console.WriteLine($"• {product.Name} ({product.Type}, {product.Color}) - {product.Calories} ккал");
                    }
                }
                Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
            }
            else
            {
                Console.WriteLine("Некорректное значение!");
            }
        }

        static async Task ShowProductsInCaloriesRangeAsync()
        {
            Console.Write("Введите минимальную калорийность: ");
            if (!int.TryParse(Console.ReadLine(), out int minCalories))
            {
                Console.WriteLine("Некорректное значение!");
                return;
            }

            Console.Write("Введите максимальную калорийность: ");
            if (!int.TryParse(Console.ReadLine(), out int maxCalories))
            {
                Console.WriteLine("Некорректное значение!");
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            var products = await _currentProvider.GetProductsInCaloriesRangeAsync(minCalories, maxCalories);
            stopwatch.Stop();

            Console.WriteLine($"\nПродукты с калорийностью от {minCalories} до {maxCalories} ккал:");
            if (products.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
            }
            else
            {
                foreach (var product in products)
                {
                    Console.WriteLine($"• {product.Name} ({product.Type}, {product.Color}) - {product.Calories} ккал");
                }
            }
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ShowYellowRedProductsAsync()
        {
            var stopwatch = Stopwatch.StartNew();
            var products = await _currentProvider.GetYellowRedProductsAsync();
            stopwatch.Stop();

            Console.WriteLine("\nЖелтые или красные продукты:");
            if (products.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
            }
            else
            {
                foreach (var product in products)
                {
                    Console.WriteLine($"• {product.Name} ({product.Type}, {product.Color}) - {product.Calories} ккал");
                }
            }
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task ShowDataManagementMenuAsync()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== УПРАВЛЕНИЕ ДАННЫМИ ===");
                Console.WriteLine("1 - Добавить продукт");
                Console.WriteLine("2 - Обновить продукт");
                Console.WriteLine("3 - Удалить продукт");
                Console.WriteLine("0 - Назад");
                Console.Write("Выбор: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": await AddProductAsync(); break;
                    case "2": await UpdateProductAsync(); break;
                    case "3": await DeleteProductAsync(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        static async Task AddProductAsync()
        {
            Console.WriteLine("\n=== ДОБАВЛЕНИЕ ПРОДУКТА ===");

            var product = new Product();
            Console.Write("Название: ");
            product.Name = Console.ReadLine();
            Console.Write("Тип (овощ/фрукт): ");
            product.Type = Console.ReadLine();
            Console.Write("Цвет: ");
            product.Color = Console.ReadLine();
            Console.Write("Калории: ");
            if (!int.TryParse(Console.ReadLine(), out int calories))
            {
                Console.WriteLine("Некорректное значение калорий!");
                return;
            }
            product.Calories = calories;

            var stopwatch = Stopwatch.StartNew();
            int result = await _currentProvider.AddProductAsync(product);
            stopwatch.Stop();

            if (result > 0)
            {
                Console.WriteLine($" Продукт успешно добавлен!");
            }
            else
            {
                Console.WriteLine($" Ошибка при добавлении продукта");
            }
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task UpdateProductAsync()
        {
            Console.WriteLine("\n=== ОБНОВЛЕНИЕ ПРОДУКТА ===");

            var products = await _currentProvider.GetAllProductsAsync();
            if (products.Count == 0)
            {
                Console.WriteLine("Нет продуктов для обновления.");
                return;
            }

            Console.WriteLine("Список продуктов:");
            foreach (var prod in products)
            {
                Console.WriteLine($"{prod.Id}. {prod.Name} ({prod.Type}, {prod.Color}) - {prod.Calories} ккал");
            }

            Console.Write("\nВведите ID продукта для обновления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некорректный ID!");
                return;
            }

            var existingProduct = products.Find(p => p.Id == id);
            if (existingProduct == null)
            {
                Console.WriteLine("Продукт с указанным ID не найден!");
                return;
            }

            var product = new Product { Id = id };
            Console.Write($"Новое название [{existingProduct.Name}]: ");
            var nameInput = Console.ReadLine();
            product.Name = string.IsNullOrWhiteSpace(nameInput) ? existingProduct.Name : nameInput;

            Console.Write($"Новый тип [{existingProduct.Type}]: ");
            var typeInput = Console.ReadLine();
            product.Type = string.IsNullOrWhiteSpace(typeInput) ? existingProduct.Type : typeInput;

            Console.Write($"Новый цвет [{existingProduct.Color}]: ");
            var colorInput = Console.ReadLine();
            product.Color = string.IsNullOrWhiteSpace(colorInput) ? existingProduct.Color : colorInput;

            Console.Write($"Новые калории [{existingProduct.Calories}]: ");
            var caloriesInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(caloriesInput))
            {
                product.Calories = existingProduct.Calories;
            }
            else if (!int.TryParse(caloriesInput, out int calories))
            {
                Console.WriteLine("Некорректное значение калорий!");
                return;
            }
            else
            {
                product.Calories = calories;
            }

            var stopwatch = Stopwatch.StartNew();
            int result = await _currentProvider.UpdateProductAsync(product);
            stopwatch.Stop();

            if (result > 0)
            {
                Console.WriteLine($" Продукт успешно обновлен!");
            }
            else
            {
                Console.WriteLine($" Ошибка при обновлении продукта");
            }
            Console.WriteLine($" Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }

        static async Task DeleteProductAsync()
        {
            Console.WriteLine("\n=== УДАЛЕНИЕ ПРОДУКТА ===");

            var products = await _currentProvider.GetAllProductsAsync();
            if (products.Count == 0)
            {
                Console.WriteLine("Нет продуктов для удаления.");
                return;
            }

            Console.WriteLine("Список продуктов:");
            foreach (var prod in products)
            {
                Console.WriteLine($"{prod.Id}. {prod.Name} ({prod.Type}, {prod.Color}) - {prod.Calories} ккал");
            }

            Console.Write("\nВведите ID продукта для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некорректный ID!");
                return;
            }

            Console.Write("Вы уверены, что хотите удалить этот продукт? (y/n): ");
            if (Console.ReadLine().ToLower() != "y") return;

            var stopwatch = Stopwatch.StartNew();
            int result = await _currentProvider.DeleteProductAsync(id);
            stopwatch.Stop();

            if (result > 0)
            {
                Console.WriteLine($" Продукт успешно удален!");
            }
            else
            {
                Console.WriteLine($" Ошибка при удалении продукта или продукт не найден");
            }
            Console.WriteLine($"Время выполнения: {stopwatch.Elapsed.TotalSeconds:F2} сек.");
        }
    }
}