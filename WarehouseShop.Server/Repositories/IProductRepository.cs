using WarehouseShop.Shared.Models;

namespace WarehouseShop.Server.Repositories
{
    public interface IProductRepository
    {
        List<Product> GetAll();
        Product? GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
        List<Product> Search(string searchTerm);
    }
}