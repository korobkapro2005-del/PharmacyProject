using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Server.DTOs.Sales;
using Pharmacy.Server.Services;
using System.Security.Claims;

namespace Pharmacy.Server.Controllers
{
    // Маршрут: /api/Sale
    [Route("api/[controller]")]
    [ApiController]
    // Ограничиваем доступ только для роли Фармацевт и Администратор
    [Authorize(Roles = "Pharmacist,Administrator")]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SaleController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        // POST: /api/Sale/process
        [HttpPost("process")]
        public async Task<IActionResult> ProcessSale([FromBody] SaleRequest request)
        {
            // Получаем UserID из JWT-токена (гарантировано, что он есть благодаря [Authorize])
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Невозможно определить ID пользователя из токена.");
            }

            // Вставляем ID текущего пользователя в запрос
            request.UserId = userId;

            try
            {
                int saleId = await _saleService.ProcessSaleAsync(request);
                // Пункт 7: Печать чека (виртуальная). Возвращаем данные для чека.
                return Ok(new { Message = "Продажа успешно оформлена.", SaleId = saleId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Недостаточно товара и другие ошибки
            }
            catch (Exception ex)
            {
                // Логирование:
                return StatusCode(500, "Ошибка сервера при оформлении продажи.");
            }
        }

        // POST: /api/Sale/return
        [HttpPost("return")]
        public async Task<IActionResult> ProcessReturn(
            [FromQuery] int saleItemId,
            [FromQuery] int quantityReturned,
            [FromQuery] string reason)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Невозможно определить ID пользователя из токена.");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                return BadRequest("Необходимо указать причину возврата.");
            }

            try
            {
                var result = await _saleService.ProcessReturnAsync(saleItemId, quantityReturned, reason, userId);
                if (result)
                {
                    return Ok("Возврат успешно оформлен.");
                }
                return NotFound("Позиция продажи не найдена.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // =======================================================
        // РЕЗЕРВИРОВАНИЕ ТОВАРОВ (Пункт 9)
        // =======================================================

        // POST: /api/Sale/reserve
        [HttpPost("reserve")]
        public async Task<IActionResult> CreateReservation([FromBody] ReservationRequest request)
        {
            // Получаем UserID из JWT-токена
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Невозможно определить ID пользователя из токена.");
            }

            try
            {
                int reservationId = await _saleService.CreateReservationAsync(request, userId);
                return Ok(new { Message = "Товар успешно зарезервирован.", ReservationId = reservationId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Недостаточно товара
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка сервера при резервировании.");
            }
        }

        // POST: /api/Sale/fulfill-reservation/5
        [HttpPost("fulfill-reservation/{reservationId}")]
        public async Task<IActionResult> FulfillReservation(int reservationId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Невозможно определить ID пользователя из токена.");
            }

            if (await _saleService.FulfillReservationAsync(reservationId, userId))
            {
                return Ok("Резервирование успешно закрыто (исполнено).");
            }
            return NotFound("Активное резервирование не найдено.");
        }

        // POST: /api/Sale/cancel-reservation/5
        [HttpPost("cancel-reservation/{reservationId}")]
        public async Task<IActionResult> CancelReservation(int reservationId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Невозможно определить ID пользователя из токена.");
            }

            if (await _saleService.CancelReservationAsync(reservationId, userId))
            {
                return Ok("Резервирование успешно отменено.");
            }
            return NotFound("Активное резервирование не найдено.");
        }
        // GET: /api/Sale/batches (Пункт 10)
        [HttpGet("batches")]
        public async Task<IActionResult> GetBatchBalances([FromQuery] int? pharmacyId)
        {
            var balances = await _saleService.GetBatchBalancesAsync(pharmacyId);
            return Ok(balances);
        }
    }
}