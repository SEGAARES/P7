using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using P7.Domain;

namespace P7.Infrastructure
{
    public class DatabaseProductRepository : IProductRepository
    {
        private readonly string _connectionString =
            "Data Source=products.db";

        public DatabaseProductRepository()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL,
                Price REAL NOT NULL,
                Photo TEXT
            );";

            command.ExecuteNonQuery();
        }

        public void Add(Product product)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"INSERT INTO Products (Id, Name, Price, Photo)
              VALUES ($id, $name, $price, $photo);";

            command.Parameters.AddWithValue("$id", product.Id);
            command.Parameters.AddWithValue("$name", product.Name);
            command.Parameters.AddWithValue("$price", product.Price);
            command.Parameters.AddWithValue("$photo", product.Photo);

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"DELETE FROM Products WHERE Id = $id;";

            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        public Product GetById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"SELECT Id, Name, Price, Photo
              FROM Products
              WHERE Id = $id;";

            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    Photo = reader.GetString(3)
                };
            }

            return null;
        }

        public IEnumerable<Product> GetAll()
        {
            var products = new List<Product>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"SELECT Id, Name, Price, Photo FROM Products;";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    Photo = reader.GetString(3)
                });
            }

            return products;
        }

        public IEnumerable<Product> SearchByName(string name)
        {
            var products = new List<Product>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"SELECT Id, Name, Price, Photo
              FROM Products
              WHERE Name LIKE $name;";

            command.Parameters.AddWithValue("$name", $"%{name}%");

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    Photo = reader.GetString(3)
                });
            }

            return products;
        }
    }
}
