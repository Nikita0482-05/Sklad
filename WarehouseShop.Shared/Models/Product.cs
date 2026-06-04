namespace WarehouseShop.Shared.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;      
        public string Type { get; set; } = string.Empty;      
        public int Quantity { get; set; }                     
        public string Location { get; set; } = string.Empty;  
    }
}