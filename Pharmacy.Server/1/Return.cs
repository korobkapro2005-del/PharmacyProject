using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    public class Return
    {
        [Key]
        public int ReturnID { get; set; }
        public int SaleItemID { get; set; } // Ссылка на позицию в чеке
        public int UserID { get; set; } // Кто оформил
        public DateTime ReturnDate { get; set; }
        public int QuantityReturned { get; set; }
        public string Reason { get; set; }

        public virtual SaleItem SaleItem { get; set; }
        public virtual User User { get; set; }
    }
}
