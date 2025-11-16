using System;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.DTOs.Inventory
{
    // DTO для регистрации новой партии
    public class BatchRegistrationDto
    {
        [Required]
        public int ProductID { get; set; }
        [Required]
        public int PharmacyID { get; set; }
        [Required]
        public string BatchNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int QuantityInStock { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
    }
}