using Pharmacy.Server.DTOs.Products;
using Pharmacy.Server.Models;

namespace Pharmacy.Server.Services
{
    public interface IProductService
    {
        // 1. Просмотр и фильтрация каталога
        Task<IEnumerable<ProductListItemDto>> GetFilteredProductsAsync(
            string searchText,
            int? categoryId,
            int? substanceId,
            bool inStockOnly,
            int? symptomId,
            string manufacturerName);

        // 2. Просмотр информации о товаре и наличии
        Task<ProductDetailsDto> GetProductDetailsAsync(int productId);

        // 3. Получение справочников для фильтров
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<IEnumerable<ActiveSubstance>> GetAllSubstancesAsync();
    }
}