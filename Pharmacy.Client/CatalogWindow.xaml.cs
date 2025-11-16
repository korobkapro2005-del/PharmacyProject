using Pharmacy.Client.DTOs;
using Pharmacy.Client.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pharmacy.Client
{
    public partial class CatalogWindow : Window
    {
        private readonly ApiService _apiService;

        public List<ProductListItemDto> Products { get; set; } = new List<ProductListItemDto>();

        public CatalogWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;

            this.DataContext = this;
            LoadProductsAsync(); // Загружаем данные при открытии окна
        }

        private async void LoadProductsAsync()
        {
            LoadingTextBlock.Visibility = Visibility.Visible;
            ProductDataGrid.Visibility = Visibility.Collapsed;
            StatusTextBlock.Text = "Загрузка...";

            // Получение параметров из полей ввода
            string searchText = SearchTextBox.Text;
            int? categoryId = null;
            if (int.TryParse(CategoryTextBox.Text, out int catId) && catId > 0)
            {
                categoryId = catId;
            }
            bool inStockOnly = InStockOnlyCheckBox.IsChecked ?? false;

            // Вызов сервиса
            var productsList = await _apiService.GetFilteredProductsAsync(
                searchText: searchText,
                categoryId: categoryId,
                inStockOnly: inStockOnly
            );

            Products = productsList ?? new List<ProductListItemDto>();

            // Обновление UI
            ProductDataGrid.ItemsSource = Products;
            ProductDataGrid.Items.Refresh(); // Обновление привязанного списка

            LoadingTextBlock.Visibility = Visibility.Collapsed;
            ProductDataGrid.Visibility = Visibility.Visible;

            StatusTextBlock.Text = $"Найдено {Products.Count} товаров.";
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadProductsAsync(); // Перезапускаем загрузку с новыми фильтрами
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            // Демонстрация: открытие окна с деталями
            if (sender is Button button && button.Tag is int productId)
            {
                MessageBox.Show($"Открывается детализация для товара ID: {productId}. Необходимо реализовать ProductDetailsWindow и метод GetProductDetailsAsync в ApiService.", "Подробная информация");
            }
        }
    }
}