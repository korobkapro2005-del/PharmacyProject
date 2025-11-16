using Pharmacy.Server.DTOs.Inventory;
using Pharmacy.Server.DTOs.Analysis;
using Pharmacy.Server.Models;
using Pharmacy.Server.DTOs.Users;

namespace Pharmacy.Server.Services
{
    public interface IAdminService
    {
        // 1. Управление товарами (Пункт 11)
        Task<int> CreateProductAsync(ProductManagementDto dto);
        Task UpdateProductAsync(int productId, ProductManagementDto dto);
        Task DeleteProductAsync(int productId);

        // 2. Регистрация партий (Пункт 12)
        Task<int> RegisterBatchAsync(BatchRegistrationDto dto);

        // 3. Списание просрочки (Пункт 13)
        Task<int> DisposeExpiredBatchesAsync();

        // 4. Формирование заказов (Пункт 14)
        Task<int> CreateSupplierOrderAsync(List<SupplierOrderItemDto> items, int adminId, string supplierName);
        Task UpdateOrderStatusAsync(int orderId, string status);

        // 5. Аналитика (Пункт 15 и 16)
        Task<IEnumerable<AbcAnalysisResultDto>> PerformAbcAnalysisAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<SalesSummaryDto>> GetSalesAnalysisAsync(DateTime startDate, DateTime endDate);

        // 6. Управление пользователями (Пункт 17)
        Task<User> CreateUserAsync(UserRegistrationDto dto);
        Task UpdateUserRoleAsync(int userId, int newRoleId);
        Task<IEnumerable<User>> GetAllUsersAsync(); // <--- ДОБАВЛЕНО
        Task<IEnumerable<Role>> GetAllRolesAsync(); // <--- ДОБАВЛЕНО
    }
}