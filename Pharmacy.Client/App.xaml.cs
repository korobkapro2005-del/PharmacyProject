using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Windows;
using Pharmacy.Client.Services; // Будет создан ниже


namespace Pharmacy.Client
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            // 1. Настройка конфигурации (строка подключения к API)
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration configuration = builder.Build();

            // 2. Настройка контейнера DI
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection, configuration);

            ServiceProvider = serviceCollection.BuildServiceProvider();

            // 3. Запуск главного окна
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        private void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Настройки API URL
            services.AddSingleton(configuration.GetSection("ApiSettings").Get<ApiSettings>());

            // --- ДОБАВЛЕНА РЕГИСТРАЦИЯ AdminDashboard ---
            services.AddTransient<AdminDashboard>();
            // ----------------------------------------------
            services.AddTransient<PharmacistDashboard>();

            services.AddTransient<CatalogWindow>();

            // 1. Регистрация HttpClient и ApiService
            services.AddHttpClient<ApiService>(); // Регистрируем HttpClient и ApiService
            services.AddSingleton<AuthStore>(); // Хранилище токена (будет создано ниже)

            // 2. Регистрация View/ViewModel (для MVVM)
            services.AddTransient<MainWindow>();
            // В реальном MVVM здесь регистрируются ViewModel-и
        }
    }

    // Класс для чтения настроек
    public class ApiSettings
    {
        public string BaseUrl { get; set; }
    }
}