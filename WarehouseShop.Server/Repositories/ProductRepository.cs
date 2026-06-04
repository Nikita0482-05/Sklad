using WarehouseShop.Server.Data;
using WarehouseShop.Shared.Models;

namespace WarehouseShop.Server.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;

        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }

        public List<Product> GetAll()
        {
            return _db.Products.ToList();
        }

        public Product? GetById(int id)
        {
            return _db.Products.Find(id);
        }

        public void Add(Product product)
        {
            _db.Products.Add(product);
            _db.SaveChanges();
        }

        public void Update(Product product)
        {
            _db.Products.Update(product);
            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var product = _db.Products.Find(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                _db.SaveChanges();
            }
        }

        public List<Product> Search(string searchTerm)
        {
            return _db.Products
                .Where(p => p.Name.Contains(searchTerm) || p.Type.Contains(searchTerm))
                .ToList();
        }
    }
}