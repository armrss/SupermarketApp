using Microsoft.Data.Sqlite;
using Supermarket.Shared.Models;
using System.Collections.Generic;

namespace Supermarket.Server.Repositories
{
    public class SqlProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public SqlProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IEnumerable<Product> GetAll()
        {
            var products = new List<Product>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Category, Price, Stock FROM Products";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Category = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    Stock = reader.GetDouble(4)
                });
            }
            return products;
        }

        public Product GetById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Category, Price, Stock FROM Products WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Category = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    Stock = reader.GetDouble(4)
                };
            }
            return null;
        }

        public void Add(Product product)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Products (Name, Category, Price, Stock) VALUES (@name, @category, @price, @stock)";
            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@category", product.Category);
            command.Parameters.AddWithValue("@price", product.Price);
            command.Parameters.AddWithValue("@stock", product.Stock);
            command.ExecuteNonQuery();
        }

        public void Update(Product product)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Products SET Name = @name, Category = @category, Price = @price, Stock = @stock WHERE Id = @id";
            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@category", product.Category);
            command.Parameters.AddWithValue("@price", product.Price);
            command.Parameters.AddWithValue("@stock", product.Stock);
            command.Parameters.AddWithValue("@id", product.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Products WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        public IEnumerable<Product> Search(string name = null, string category = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var products = new List<Product>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            var sql = "SELECT Id, Name, Category, Price, Stock FROM Products WHERE 1=1";
            if (!string.IsNullOrEmpty(name))
            {
                sql += " AND Name LIKE @name";
                command.Parameters.AddWithValue("@name", $"%{name}%");
            }
            if (!string.IsNullOrEmpty(category))
            {
                sql += " AND Category = @category";
                command.Parameters.AddWithValue("@category", category);
            }
            if (minPrice.HasValue)
            {
                sql += " AND Price >= @minPrice";
                command.Parameters.AddWithValue("@minPrice", minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                sql += " AND Price <= @maxPrice";
                command.Parameters.AddWithValue("@maxPrice", maxPrice.Value);
            }
            command.CommandText = sql;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Category = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    Stock = reader.GetDouble(4)
                });
            }
            return products;
        }
    }
}