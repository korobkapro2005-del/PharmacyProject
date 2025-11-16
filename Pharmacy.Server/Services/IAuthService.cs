using Pharmacy.Server.DTOs.Auth;
using Pharmacy.Server.Models;

namespace Pharmacy.Server.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> AuthenticateAsync(LoginRequest request);
        string GenerateJwtToken(User user, Role role);
    }
}