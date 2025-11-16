using Pharmacy.Client.DTOs;

namespace Pharmacy.Client.Services
{
    // Хранилище состояния аутентификации
    public class AuthStore
    {
        public AuthResponse CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;
        public string CurrentRole => CurrentUser?.Role;
        public string CurrentToken => CurrentUser?.Token;

        public void Login(AuthResponse user)
        {
            CurrentUser = user;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}