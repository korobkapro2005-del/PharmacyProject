using System.Collections.Generic;

namespace Pharmacy.Client.DTOs
{
    public class SaleRequest
    {
        public int PharmacyId { get; set; }
        public int ClientId { get; set; } // Для учета (если клиент зарегистрирован)
        public decimal DiscountPercentage { get; set; }
        public List<SaleItemRequest> Items { get; set; } = new List<SaleItemRequest>();
    }

    public class SaleItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}