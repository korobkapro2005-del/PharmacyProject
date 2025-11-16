using System;

namespace Pharmacy.Client.DTOs.Inventory
{
    // DTO для регистрации новой партии
    public class BatchRegistrationDto
    {
        public int ProductID { get; set; }
        public int PharmacyID { get; set; }
        public string BatchNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int QuantityInStock { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
    }
}