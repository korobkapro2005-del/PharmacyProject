using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 5. Таблица ActiveSubstances
    [Table("ActiveSubstances")]
    public class ActiveSubstance
    {
        // Убедитесь, что здесь есть атрибут [Key]
        [Key]
        public int SubstanceID { get; set; }
        public string SubstanceName { get; set; }

        // Навигационное свойство для связи "многие-ко-многим"
        public virtual ICollection<Product> Products { get; set; }
    }
}