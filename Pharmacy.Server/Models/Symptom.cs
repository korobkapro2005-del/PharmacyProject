using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    public class Symptom
    {
        [Key]
        public int SymptomID { get; set; }
        public string SymptomName { get; set; }

        // Навигационное свойство для связи "многие-ко-многим"
        public virtual ICollection<Product> Products { get; set; }
    }
}
