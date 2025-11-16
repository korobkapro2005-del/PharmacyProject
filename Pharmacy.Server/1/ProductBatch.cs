using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Server.Models
{
    // 12. Таблица ProductBatches (Партии)
    public class ProductBatch
    {
        [Key]
        public int BatchID { get; set; }
        public int ProductID { get; set; }
        public int PharmacyID { get; set; }
        public string BatchNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int QuantityInStock { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public DateTime RegistrationDate { get; set; }

        public virtual Product Product { get; set; }
        public virtual Pharmacy Pharmacy { get; set; }

        public virtual ICollection<SaleItem> SaleItems { get; set; }
    }
}