using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 13. Таблица Sales (Продажа, "Чек")
    public class Sale
    {
        [Key]
        public int SaleID { get; set; }
        public int UserID { get; set; } // Фармацевт
        public int PharmacyID { get; set; } // Филиал
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountApplied { get; set; }

        // (FinalAmount - вычисляемое, EF Core его не маппит по-умолчанию)

        public virtual User User { get; set; }
        public virtual Pharmacy Pharmacy { get; set; }
        public virtual ICollection<SaleItem> SaleItems { get; set; }
    }
}
