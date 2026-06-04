using WarehouseShop.Server.Services;
using Xunit;

namespace WarehouseShop.Tests
{
    public class PasswordHasherTests
    {
        [Fact]
        public void HashPassword_ReturnsSameHashForSamePassword()
        {
            string password = "admin123";
            string hash1 = PasswordHasher.HashPassword(password);
            string hash2 = PasswordHasher.HashPassword(password);
            Assert.Equal(hash1, hash2);
        }

        [Fact]
        public void HashPassword_ReturnsDifferentHashForDifferentPasswords()
        {
            string password1 = "admin123";
            string password2 = "wrong";
            string hash1 = PasswordHasher.HashPassword(password1);
            string hash2 = PasswordHasher.HashPassword(password2);
            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void HashPassword_EmptyPassword_DoesNotThrowException()
        {
            string password = "";
            var exception = Record.Exception(() => PasswordHasher.HashPassword(password));
            Assert.Null(exception);
        }
    }
}