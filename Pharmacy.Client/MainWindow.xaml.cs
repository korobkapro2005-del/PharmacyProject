using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Client.Services;
using System.Windows;

namespace Pharmacy.Client
{
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly AuthStore _authStore;

        public MainWindow(ApiService apiService, AuthStore authStore)
        {
            InitializeComponent();
            _apiService = apiService;
            _authStore = authStore;
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            StatusTextBlock.Text = "Попытка входа...";
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                StatusTextBlock.Text = "Введите логин и пароль.";
                return;
            }

            // Вызываем метод входа в ApiService
            var response = await _apiService.LoginAsync(username, password);

            if (response != null)
            {
                // Успешный вход
                MessageBox.Show($"Добро пожаловать, {response.FullName}! Ваша роль: {response.Role}", "Вход успешен", MessageBoxButton.OK, MessageBoxImage.Information);
                StatusTextBlock.Text = $"Успешный вход. Роль: {response.Role}";

                // --- ЛОГИКА ПЕРЕХОДА ПО РОЛЯМ ---
                if (response.Role == "Administrator")
                {
                    var adminWindow = App.ServiceProvider.GetRequiredService<AdminDashboard>();
                    adminWindow.Show();
                }
                else if (response.Role == "Pharmacist")
                {
                    var pharmacistWindow = App.ServiceProvider.GetRequiredService<PharmacistDashboard>();
                    pharmacistWindow.Show();
                }
                else // Гость (или любая другая роль по умолчанию)
                {
                    var catalogWindow = App.ServiceProvider.GetRequiredService<CatalogWindow>();
                    catalogWindow.Show();
                }
                // --- КОНЕЦ ЛОГИКИ ПЕРЕХОДА ---

                this.Close();

            }
            else
            {
                // Неудачный вход
                StatusTextBlock.Text = "Неверное имя пользователя или пароль.";
            }
        }
    }
}