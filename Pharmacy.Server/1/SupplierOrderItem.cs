using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 18. Таблица SupplierOrderItems (Позиции заказа поставщику)
    public class SupplierOrderItem
    {
        [Key]
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int QuantityOrdered { get; set; }

        // Навигационные свойства
        public virtual SupplierOrder Order { get; set; }
        public virtual Product Product { get; set; }
    }
}