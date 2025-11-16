using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.DTOs.Users
{
    // DTO для регистрации нового пользователя Администратором (Пункт 17)
    public class UserRegistrationDto
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string FullName { get; set; }
        // ID роли (1 - Администратор, 2 - Фармацевт)
        public int RoleID { get; set; } = 2;
        public bool IsActive { get; set; } = true;
    }
}