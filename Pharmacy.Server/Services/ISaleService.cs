using Pharmacy.Server.DTOs.Sales;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pharmacy.Server.Services
{
    public interface ISaleService
    {
        Task<int> ProcessSaleAsync(SaleRequest request);
        Task<bool> ProcessReturnAsync(int saleItemId, int quantityReturned, string reason, int userId);
        Task<IEnumerable<BatchBalanceDto>> GetBatchBalancesAsync(int? pharmacyId = null);

        // НОВЫЕ МЕТОДЫ: РЕЗЕРВИРОВАНИЕ
        Task<int> CreateReservationAsync(ReservationRequest request, int userId);
        Task<bool> FulfillReservationAsync(int reservationId, int userId);
        Task<bool> CancelReservationAsync(int reservationId, int userId);
    }
}