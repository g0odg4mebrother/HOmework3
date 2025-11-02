using Microsoft.IdentityModel.Protocols;
using System;
using System.Configuration;

namespace FruitsVegetablesApp
{
    public static class DatabaseProviderFactory
    {
        public static IDatabaseProvider CreateProvider(DatabaseType dbType)
        {
            string connectionString = GetConnectionString(dbType);

            return dbType switch
            {
                DatabaseType.SqlServer => new SqlServerProvider { ConnectionString = connectionString },
                DatabaseType.Sqlite => new SqlServerProvider { ConnectionString = connectionString }, // Для простоты используем SQL Server
                _ => throw new ArgumentException("Неподдерживаемый тип базы данных")
            };
        }

        private static string GetConnectionString(DatabaseType dbType)
        {
            try
            {
                return dbType switch
                {
                    DatabaseType.SqlServer => ConfigurationManager.ConnectionStrings["SqlServerConnection"]?.ConnectionString
                                             ?? @"Server=(localdb)\MSSQLLocalDB;Database=FruitsVegetables;Trusted_Connection=True;",
                    DatabaseType.Sqlite => ConfigurationManager.ConnectionStrings["SqliteConnection"]?.ConnectionString
                                          ?? "Data Source=FruitsVegetables.db;Version=3;",
                    _ => throw new ArgumentException("Неподдерживаемый тип базы данных")
                };
            }
            catch
            {
                // Fallback connection strings
                return dbType switch
                {
                    DatabaseType.SqlServer => @"Server=(localdb)\MSSQLLocalDB;Database=FruitsVegetables;Trusted_Connection=True;",
                    DatabaseType.Sqlite => "Data Source=FruitsVegetables.db;Version=3;",
                    _ => throw new ArgumentException("Неподдерживаемый тип базы данных")
                };
            }
        }
    }
}