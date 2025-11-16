using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Server.DTOs.Inventory;
using Pharmacy.Server.Services;
using System.Security.Claims;
using System.Collections.Generic;
using Pharmacy.Server.DTOs.Users;
using Pharmacy.Server.DTOs.Analysis;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Pharmacy.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Защита: только для Администратора
    [Authorize(Roles = "Administrator")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        private int GetAdminId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                throw new UnauthorizedAccessException("Невозможно определить ID администратора.");
            }
            return userId;
        }

        // =======================================================
        // УПРАВЛЕНИЕ ТОВАРАМИ (Пункт 11)
        // =======================================================
        // POST: /api/Admin/product
        [HttpPost("product")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductManagementDto dto)
        {
            try
            {
                var productId = await _adminService.CreateProductAsync(dto);
                return CreatedAtAction(nameof(CreateProduct), new { id = productId }, dto);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка при создании товара: {ex.Message}");
            }
        }

        // PUT: /api/Admin/product/5
        [HttpPut("product/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductManagementDto dto)
        {
            try
            {
                await _adminService.UpdateProductAsync(id, dto);
                return NoContent(); // 204 Success
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Товар не найден.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка при обновлении товара: {ex.Message}");
            }
        }

        // DELETE: /api/Admin/product/5
        [HttpDelete("product/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                await _adminService.DeleteProductAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Товар не найден.");
            }
        }

        // =======================================================
        // УПРАВЛЕНИЕ ПАРТИЯМИ (Пункт 12 и 13)
        // =======================================================

        // POST: /api/Admin/batch
        [HttpPost("batch")]
        public async Task<IActionResult> RegisterBatch([FromBody] BatchRegistrationDto dto)
        {
            try
            {
                var batchId = await _adminService.RegisterBatchAsync(dto);
                return Ok(new { BatchId = batchId, Message = "Партия успешно зарегистрирована." });
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка при регистрации партии: {ex.Message}");
            }
        }

        // POST: /api/Admin/dispose-expired
        [HttpPost("dispose-expired")]
        public async Task<IActionResult> DisposeExpiredBatches()
        {
            try
            {
                var disposedCount = await _adminService.DisposeExpiredBatchesAsync();
                return Ok(new { DisposedCount = disposedCount, Message = $"Успешно списано {disposedCount} единиц просроченного товара." });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при списании просроченных товаров.");
            }
        }

        // =======================================================
        // ЗАКАЗЫ ПОСТАВЩИКАМ (Пункт 14)
        // =======================================================

        // POST: /api/Admin/order
        [HttpPost("order")]
        public async Task<IActionResult> CreateSupplierOrder([FromBody] SupplierOrderRequest request)
        {
            try
            {
                var adminId = GetAdminId();
                var orderId = await _adminService.CreateSupplierOrderAsync(request.Items, adminId, request.SupplierName);
                return Ok(new { OrderId = orderId, Message = "Заказ поставщику успешно сформирован." });
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка при формировании заказа: {ex.Message}");
            }
        }

        // PUT: /api/Admin/order/status/5?status=Completed
        [HttpPut("order/status/{id}")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromQuery] string status)
        {
            try
            {
                await _adminService.UpdateOrderStatusAsync(id, status);
                return Ok($"Статус заказа {id} обновлен до '{status}'.");
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Заказ не найден.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("analysis/abc")]
        public async Task<IActionResult> PerformAbcAnalysis(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            if (startDate >= endDate)
            {
                return BadRequest("Дата начала должна быть раньше даты окончания.");
            }

            var results = await _adminService.PerformAbcAnalysisAsync(startDate, endDate);

            if (!results.Any())
            {
                return NotFound("Нет данных о продажах за указанный период.");
            }

            return Ok(results);
        }

        // GET: /api/Admin/analysis/sales?startDate=...&endDate=...
        [HttpGet("analysis/sales")]
        public async Task<IActionResult> GetSalesAnalysis(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            if (startDate >= endDate)
            {
                return BadRequest("Дата начала должна быть раньше даты окончания.");
            }

            var summary = await _adminService.GetSalesAnalysisAsync(startDate, endDate);

            if (summary.FirstOrDefault()?.TotalTransactions == 0)
            {
                return NotFound("Нет данных о продажах за указанный период.");
            }

            return Ok(summary.FirstOrDefault());
        }
        [HttpPost("user/register")]
        public async Task<IActionResult> RegisterUser([FromBody] UserRegistrationDto dto)
        {
            try
            {
                var newUser = await _adminService.CreateUserAsync(dto);
                // Возвращаем только публичные данные
                return Ok(new { UserId = newUser.UserID, Username = newUser.Username, FullName = newUser.FullName });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: /api/Admin/user/role/5?roleId=2
        [HttpPut("user/role/{id}")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromQuery] int roleId)
        {
            try
            {
                await _adminService.UpdateUserRoleAsync(id, roleId);
                return Ok($"Роль пользователя {id} успешно обновлена на RoleID {roleId}.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: /api/Admin/users (Для отображения списка в админ-панели)
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _adminService.GetAllUsersAsync(); // <-- ИСПРАВЛЕНО
            return Ok(users.Select(u => new
            {
                u.UserID,
                u.Username,
                u.FullName,
                RoleName = u.Role.RoleName,
                u.IsActive
            }));
        }

        // GET: /api/Admin/roles
        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _adminService.GetAllRolesAsync(); // <-- ИСПРАВЛЕНО (Теперь использует сервис)
            return Ok(roles);
        }
    }
}