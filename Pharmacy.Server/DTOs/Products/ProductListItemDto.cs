namespace Pharmacy.Server.DTOs.Products
{
    // DTO для краткого отображения товара в каталоге
    public class ProductListItemDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        // Минимальная цена среди всех партий (для каталога)
        public decimal MinSalePrice { get; set; }
        // Общее количество на складах (для фильтрации "По наличию")
        public int TotalQuantity { get; set; }
    }
}