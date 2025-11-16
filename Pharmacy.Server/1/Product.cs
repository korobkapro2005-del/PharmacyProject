using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 8. Таблица Products (основная)
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        public int CategoryID { get; set; }
        public int ManufacturerID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string Instructions { get; set; }
        public string Contraindications { get; set; }
        public string SideEffects { get; set; }

        // Связь "к одному"
        public virtual Category Category { get; set; }
        public virtual Manufacturer Manufacturer { get; set; }

        // Связь "ко многим"
        public virtual ICollection<ProductBatch> ProductBatches { get; set; }

        // Связи "многие-ко-многим"
        public virtual ICollection<ActiveSubstance> ActiveSubstances { get; set; }
        public virtual ICollection<Symptom> Symptoms { get; set; }

        // Связь "само-на-себя" (Аналоги)
        public virtual ICollection<Product> Analogs { get; set; }
        public virtual ICollection<Product> AnalogOf { get; set; }
    }
}