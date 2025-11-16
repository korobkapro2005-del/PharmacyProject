using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 1. Таблица Roles
    public class Role
    {
        [Key]
        public int RoleID { get; set; }
        public string RoleName { get; set; }

        // Навигационное свойство: у одной роли много пользователей
        public virtual ICollection<User> Users { get; set; }
    }
}