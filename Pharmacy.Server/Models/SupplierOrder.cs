using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 17. Таблица SupplierOrders (Заказы поставщикам)
    public class SupplierOrder
    {
        [Key]
        public int OrderID { get; set; }
        public int UserID { get; set; } // Администратор
        public string SupplierName { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; } // Дата может быть null
        public string Status { get; set; } // Pending, Completed, Cancelled

        // Навигационные свойства
        public virtual User User { get; set; }
        public virtual ICollection<SupplierOrderItem> OrderItems { get; set; }
    }
}