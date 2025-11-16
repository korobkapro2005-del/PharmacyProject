namespace Pharmacy.Server.DTOs.Auth
{
    // Объект, который клиент отправляет при попытке входа
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}