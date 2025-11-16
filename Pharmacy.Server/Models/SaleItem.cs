using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    public class SaleItem
    {
        [Key]
        public int SaleItemID { get; set; }
        public int SaleID { get; set; }
        public int BatchID { get; set; } // Конкретная партия
        public int QuantitySold { get; set; }
        public decimal PriceAtSale { get; set; }

        public virtual Sale Sale { get; set; }
        public virtual ProductBatch Batch { get; set; }

        public virtual ICollection<Return> Returns { get; set; }
    }
}
