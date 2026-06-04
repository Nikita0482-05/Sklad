namespace WarehouseShop.Shared.Dtos
{
    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}