namespace Pharmacy.Server.DTOs.Products
{
    // DTO для детальной информации о товаре (Пункт 3)
    public class ProductDetailsDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Instructions { get; set; }        // Инструкция по применению
        public string Contraindications { get; set; }   // Противопоказания
        public string SideEffects { get; set; }         // Побочные эффекты

        public string Category { get; set; }
        public string Manufacturer { get; set; }

        // Дополнительная информация для фильтров/аналогов
        public List<string> ActiveSubstances { get; set; } // Действующие вещества
        public List<string> Analogs { get; set; } // Список названий аналогов

        // Информация о наличии (Пункт 4)
        public List<AvailabilityDto> Availability { get; set; }
    }

    // Вспомогательный класс для отображения наличия в аптеках
    public class AvailabilityDto
    {
        public int PharmacyId { get; set; }
        public string Address { get; set; }
        public int Quantity { get; set; } // Общее количество всех партий в этой аптеке
    }
}