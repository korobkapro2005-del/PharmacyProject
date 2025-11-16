using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Server.DTOs.Auth;
using Pharmacy.Server.Services;

namespace Pharmacy.Server.Controllers
{
    // Маршрут: /api/Auth
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        // Внедрение сервиса через конструктор (DI)
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: /api/Auth/login
        [HttpPost("login")]
        [AllowAnonymous] // Разрешаем доступ без токена (т.к. мы его только получаем)
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Неверный запрос аутентификации.");
            }

            // Вызываем наш сервис с бизнес-логикой
            var response = await _authService.AuthenticateAsync(request);

            if (response == null)
            {
                // Неудачная попытка входа
                return Unauthorized("Неверное имя пользователя или пароль.");
            }

            // Успешный вход. Возвращаем токен и данные пользователя
            return Ok(response);
        }
    }
}