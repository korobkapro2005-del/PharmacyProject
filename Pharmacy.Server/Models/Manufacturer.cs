using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 4. Таблица Manufacturers
    public class Manufacturer
    {
        [Key]
        public int ManufacturerID { get; set; }
        public string ManufacturerName { get; set; }
        public string Country { get; set; }

        // Навигационное свойство: у производителя много товаров
        public virtual ICollection<Product> Products { get; set; }
    }
}