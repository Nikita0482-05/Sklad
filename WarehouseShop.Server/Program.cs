using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using WarehouseShop.Server.Data;
using WarehouseShop.Server.Services;
using WarehouseShop.Shared.Dtos;
using WarehouseShop.Shared.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WarehouseShop.Server.Repositories;

namespace WarehouseShop.Server
{
    class Program
    {
        private static AppDbContext _db = new AppDbContext();

        static void Main(string[] args)
        {
            _db.Database.EnsureCreated();

            var server = new TcpListener(IPAddress.Any, 8888);
            server.Start();

            Console.WriteLine("=== СКЛАДСКАЯ СЕТЬ - СЕРВЕР ЗАПУЩЕН ===");
            Console.WriteLine("Порт: 8888");
            Console.WriteLine("Ожидание подключений...\n");

            while (true)
            {
                var client = server.AcceptTcpClient();
                Console.WriteLine($"[+] Подключился клиент");
                new Thread(() => HandleClient(client)).Start();
            }
        }

        static void HandleClient(TcpClient client)
        {
            using var stream = client.GetStream();
            var buffer = new byte[4096];
            var bytesRead = stream.Read(buffer, 0, buffer.Length);
            var request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"Команда: {request}");
            var response = ProcessRequest(request);
            var responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);
            client.Close();
            Console.WriteLine($"[-] Клиент отключился\n");
        }

        static string ProcessRequest(string request)
        {
            var parts = request.Split('|');
            var command = parts[0];
            var data = parts.Length > 1 ? parts[1] : "";

            switch (command)
            {
                case "AUTH": return Authenticate(data);
                case "GET_ALL": return GetAllProducts();
                case "ADD_ORM": return AddProductOrm(data);
                case "ADD_SQL": return AddProductSql(data);
                case "UPDATE_ORM": return UpdateProductOrm(data);
                case "UPDATE_SQL": return UpdateProductSql(data);
                case "DELETE_ORM": return DeleteProductOrm(data);
                case "DELETE_SQL": return DeleteProductSql(data);
                case "SEARCH_ORM": return SearchProductsOrm(data);
                case "SEARCH_SQL": return SearchProductsSql(data);
                default: return "ERROR|Неизвестная команда";
            }
        }

        static string Authenticate(string data)
        {
            if (data.StartsWith("{")) data = data.Substring(1);
            var authReq = JsonSerializer.Deserialize<AuthRequest>(data);
            if (authReq == null) return "AUTH_FAILED";
            var user = _db.Users.FirstOrDefault(u => u.Username == authReq.Username);
            if (user != null && user.PasswordHash == PasswordHasher.HashPassword(authReq.Password))
                return $"AUTH_SUCCESS|{JsonSerializer.Serialize(new AuthResponse { Success = true, Message = "OK", Role = user.Role })}";
            return "AUTH_FAILED";
        }


        // ========== ORM МЕТОДЫ (через репозиторий) ==========
        static string GetAllProducts()
        {
            var repository = new ProductRepository(_db);
            var products = repository.GetAll();
            return $"DATA|{JsonSerializer.Serialize(products)}";
        }

        static string AddProductOrm(string data)
        {
            var product = JsonSerializer.Deserialize<Product>(data);
            var repository = new ProductRepository(_db);
            repository.Add(product!);
            return "SUCCESS|Товар добавлен (ORM)";
        }

        static string UpdateProductOrm(string data)
        {
            var product = JsonSerializer.Deserialize<Product>(data);
            var repository = new ProductRepository(_db);
            repository.Update(product!);
            return "SUCCESS|Товар обновлён (ORM)";
        }

        static string DeleteProductOrm(string id)
        {
            var repository = new ProductRepository(_db);
            repository.Delete(int.Parse(id));
            return "SUCCESS|Товар удалён (ORM)";
        }

        static string SearchProductsOrm(string searchTerm)
        {
            var repository = new ProductRepository(_db);
            var results = repository.Search(searchTerm ?? "");
            return $"DATA|{JsonSerializer.Serialize(results)}";
        }

        // ========== SQL МЕТОДЫ ==========
        static string AddProductSql(string data)
        {
            var product = JsonSerializer.Deserialize<Product>(data);
            using var conn = new SqliteConnection("Data Source=warehouse.db");
            conn.Open();
            var cmd = new SqliteCommand(
                "INSERT INTO Products (Name, Type, Quantity, Location) VALUES (@n, @t, @q, @l)",
                conn);
            cmd.Parameters.AddWithValue("@n", product!.Name);
            cmd.Parameters.AddWithValue("@t", product.Type);
            cmd.Parameters.AddWithValue("@q", product.Quantity);
            cmd.Parameters.AddWithValue("@l", product.Location);
            cmd.ExecuteNonQuery();
            return "SUCCESS|Товар добавлен (SQL)";
        }

        static string UpdateProductSql(string data)
        {
            var product = JsonSerializer.Deserialize<Product>(data);
            using var conn = new SqliteConnection("Data Source=warehouse.db");
            conn.Open();
            var cmd = new SqliteCommand(
                "UPDATE Products SET Name=@n, Type=@t, Quantity=@q, Location=@l WHERE Id=@id",
                conn);
            cmd.Parameters.AddWithValue("@id", product!.Id);
            cmd.Parameters.AddWithValue("@n", product.Name);
            cmd.Parameters.AddWithValue("@t", product.Type);
            cmd.Parameters.AddWithValue("@q", product.Quantity);
            cmd.Parameters.AddWithValue("@l", product.Location);
            cmd.ExecuteNonQuery();
            return "SUCCESS|Товар обновлён (SQL)";
        }

        static string DeleteProductSql(string id)
        {
            using var conn = new SqliteConnection("Data Source=warehouse.db");
            conn.Open();
            var cmd = new SqliteCommand("DELETE FROM Products WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", int.Parse(id));
            cmd.ExecuteNonQuery();
            return "SUCCESS|Товар удалён (SQL)";
        }

        static string SearchProductsSql(string searchTerm)
        {
            using var conn = new SqliteConnection("Data Source=warehouse.db");
            conn.Open();
            var cmd = new SqliteCommand(
                "SELECT * FROM Products WHERE Name LIKE @s OR Type LIKE @s",
                conn);
            cmd.Parameters.AddWithValue("@s", $"%{searchTerm}%");
            using var reader = cmd.ExecuteReader();
            var results = new List<Product>();
            while (reader.Read())
            {
                results.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Type = reader.GetString(2),
                    Quantity = reader.GetInt32(3),
                    Location = reader.GetString(4)
                });
            }
            return $"DATA|{JsonSerializer.Serialize(results)}";
        }
    }
}