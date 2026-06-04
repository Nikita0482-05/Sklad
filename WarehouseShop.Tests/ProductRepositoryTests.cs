using WarehouseShop.Server.Repositories;
using WarehouseShop.Shared.Models;
using Xunit;

namespace WarehouseShop.Tests
{
    public class ProductRepositoryTests
    {
        [Fact]
        public void Add_ShouldAddProductToDatabase()
        {
            using var context = TestDbContextFactory.CreateInMemoryDbContext();
            var repository = new ProductRepository(context);
            var product = new Product
            {
                Name = "Тестовый товар",
                Type = "Тест",
                Quantity = 10,
                Location = "Стеллаж Тест"
            };

            repository.Add(product);

            Assert.Single(context.Products);
            Assert.Equal("Тестовый товар", context.Products.Single().Name);
        }

        [Fact]
        public void Delete_ShouldRemoveProductFromDatabase()
        {
            using var context = TestDbContextFactory.CreateInMemoryDbContext();
            var repository = new ProductRepository(context);
            var product = new Product
            {
                Name = "Для удаления",
                Type = "Тест",
                Quantity = 1,
                Location = "Тест"
            };
            repository.Add(product);

            Assert.Single(context.Products);

            repository.Delete(product.Id);

            Assert.Empty(context.Products);
        }

        [Fact]
        public void Search_ShouldFindProductByName()
        {
            using var context = TestDbContextFactory.CreateInMemoryDbContext();
            var repository = new ProductRepository(context);
            repository.Add(new Product { Name = "Телевизор", Type = "Хрупкий", Quantity = 5, Location = "А1" });
            repository.Add(new Product { Name = "Ноутбук", Type = "Электроника", Quantity = 10, Location = "Б2" });

            var results = repository.Search("Телевизор");

            Assert.Single(results);
            Assert.Equal("Телевизор", results[0].Name);
        }

        [Fact]
        public void GetAll_ShouldReturnAllProducts()
        {
            using var context = TestDbContextFactory.CreateInMemoryDbContext();
            var repository = new ProductRepository(context);
            repository.Add(new Product { Name = "Товар 1", Type = "Тип1", Quantity = 5, Location = "А1" });
            repository.Add(new Product { Name = "Товар 2", Type = "Тип2", Quantity = 10, Location = "Б2" });

            var all = repository.GetAll();

            Assert.Equal(2, all.Count);
        }
    }
}