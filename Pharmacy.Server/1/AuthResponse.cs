namespace Pharmacy.Server.DTOs.Auth
{
    // Объект, который сервер отправляет в ответ на успешный вход
    public class AuthResponse
    {
        public string Username { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
        public string Token { get; set; } // Ключевое поле: JWT
        public DateTime Expiration { get; set; }
    }
}