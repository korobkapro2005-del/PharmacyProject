using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.Models
{
    // 16. Таблица Reservations (Резервирование товаров)
    public class Reservation
    {
        [Key]
        public int ReservationID { get; set; }
        public int ProductID { get; set; }
        public int PharmacyID { get; set; }
        public int? UserID { get; set; } // Фармацевт (может быть null)
        public string CustomerName { get; set; }
        public int QuantityReserved { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime ReservationExpiryDate { get; set; }
        public bool IsFulfilled { get; set; }

        // Навигационные свойства
        public virtual Product Product { get; set; }
        public virtual Pharmacy Pharmacy { get; set; }
        public virtual User User { get; set; }
    }
}