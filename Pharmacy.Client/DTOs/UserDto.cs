// Pharmacy.Client/DTOs/UserDto.cs
namespace Pharmacy.Client.DTOs
{
    // DTO для отображения списка пользователей Администратором
    public class UserDto
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
    }
}