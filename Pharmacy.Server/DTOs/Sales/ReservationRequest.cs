using System;

namespace Pharmacy.Server.DTOs.Sales
{
    public class ReservationRequest
    {
        public int ProductId { get; set; }
        public int PharmacyId { get; set; }
        public string CustomerName { get; set; }
        public int QuantityReserved { get; set; }
        public int ExpiryDays { get; set; } // Срок, на который резервируется товар (например, 3 дня)
    }
}