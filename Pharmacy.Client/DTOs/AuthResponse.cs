using System;

namespace Pharmacy.Client.DTOs
{
    public class AuthResponse
    {
        public string Username { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
    }
}