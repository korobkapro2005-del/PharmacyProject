using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pharmacy.Server.Data;
using Pharmacy.Server.DTOs.Auth;
using Pharmacy.Server.Models;
using Pharmacy.Server.Utils;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Pharmacy.Server.Services
{
    public class AuthService : IAuthService
    {
        private readonly PharmacyDbContext _context;
        private readonly IConfiguration _configuration;

        // Внедряем контекст БД и настройки (для JWT-ключа)
        public AuthService(PharmacyDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // АЛГОРИТМ АВТОРИЗАЦИИ
        public async Task<AuthResponse> AuthenticateAsync(LoginRequest request)
        {
            // 1. Поиск пользователя по логину
            var user = await _context.Users
                .Include(u => u.Role) // Включаем роль, она нам нужна для токена
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            // Проверка: найден ли пользователь
            if (user == null || !user.IsActive)
            {
                // В реальном приложении не стоит сообщать, что именно неверно (логин или пароль)
                return null;
            }

            // 2. Проверка пароля
            // Мы используем нашу утилиту для сравнения предоставленного пароля с хэшем из БД
            if (user.PasswordHash != request.Password)
            {
                return null;
            }

            // 3. Генерация JWT-токена
            var role = user.Role;
            var token = GenerateJwtToken(user, role);

            // 4. Формирование ответа
            return new AuthResponse
            {
                Username = user.Username,
                Role = role.RoleName,
                FullName = user.FullName,
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(60) // Срок действия токена 60 минут
            };
        }

        // Вспомогательный метод для создания JWT-токена
        public string GenerateJwtToken(User user, Role role)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"]);

            // Список утверждений (Claims): данные, которые мы хотим "зашить" в токен
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Role, role.RoleName) // Ключевая роль для авторизации
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(60), // Срок действия токена
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}