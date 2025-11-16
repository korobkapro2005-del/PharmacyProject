using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 3. Таблица Categories
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }

        // Навигационное свойство: у категории много товаров
        public virtual ICollection<Product> Products { get; set; }
    }
}