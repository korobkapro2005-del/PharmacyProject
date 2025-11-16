using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 7. Таблица Pharmacies
    public class Pharmacy
    {
        [Key]
        public int PharmacyID { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public decimal? Latitude { get; set; } // decimal? - значит, может быть null
        public decimal? Longitude { get; set; }

        // Навигационное свойство: в аптеке много партий
        public virtual ICollection<ProductBatch> ProductBatches { get; set; }
        // В аптеке много продаж
        public virtual ICollection<Sale> Sales { get; set; }
    }
}