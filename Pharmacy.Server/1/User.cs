using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 2. Таблица Users
    public class User
    {
        [Key]
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; } // Сюда мы будем класть SHA256 хэш
        public string FullName { get; set; }
        public bool IsActive { get; set; }

        // Навигационное свойство: пользователь принадлежит одной роли
        public virtual Role Role { get; set; }

        // Другие связи (какие продажи/возвраты он сделал)
        public virtual ICollection<Sale> Sales { get; set; }
        public virtual ICollection<Return> Returns { get; set; }
    }
}