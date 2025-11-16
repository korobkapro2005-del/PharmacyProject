using System;

namespace Pharmacy.Client.DTOs
{
    // DTO для краткого отображения товара в DataGrid
    public class ProductListItemDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        public decimal MinSalePrice { get; set; }
        public int TotalQuantity { get; set; }
    }
}