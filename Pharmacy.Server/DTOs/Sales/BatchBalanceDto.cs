namespace Pharmacy.Server.DTOs.Sales
{
    // DTO для просмотра остатков по партиям (Пункт 10)
    public class BatchBalanceDto
    {
        public int BatchID { get; set; }
        public string ProductName { get; set; }
        public string PharmacyAddress { get; set; }
        public string BatchNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int QuantityInStock { get; set; }
        public decimal SalePrice { get; set; }
    }
}