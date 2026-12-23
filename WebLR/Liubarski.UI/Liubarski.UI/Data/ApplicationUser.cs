using Microsoft.AspNetCore.Identity;

namespace Liubarski.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        /// Аватар пользователя (хранится в БД как массив байт)
        public byte[]? Avatar { get; set; }
    }
}