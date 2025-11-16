namespace Pharmacy.Server.DTOs.Sales
{
    // Запрос от клиента на оформление продажи
    public class SaleRequest
    {
        public int PharmacyId { get; set; } // Где происходит продажа
        public int UserId { get; set; } // Фармацевт, который продает
        // Флаг или ID карты для скидки (если реализовано)
        public bool ApplyLoyaltyDiscount { get; set; }

        // Список товаров и их количество
        public List<SaleItemRequest> Items { get; set; }
    }

    // Детали товара в продаже
    public class SaleItemRequest
    {
        public int ProductId { get; set; } // ID товара (не партии!)
        public int Quantity { get; set; }  // Сколько единиц продается
    }
}