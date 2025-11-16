using Pharmacy.Client.DTOs;
using Pharmacy.Client.Services;
using System.Collections.Generic;
using System.Windows;

namespace Pharmacy.Client
{
    public partial class PharmacistDashboard : Window
    {
        private readonly ApiService _apiService;
        private readonly AuthStore _authStore;

        // Локальное хранилище для товаров в текущем чеке
        private List<SaleItemRequest> CurrentSaleItems { get; set; } = new List<SaleItemRequest>();

        public PharmacistDashboard(ApiService apiService, AuthStore authStore)
        {
            InitializeComponent();
            _apiService = apiService;
            _authStore = authStore;

            UserTextBlock.Text = $"Пользователь: {_authStore.CurrentUser.FullName} ({_authStore.CurrentRole})";
            SaleItemsDataGrid.ItemsSource = CurrentSaleItems;
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(NewProductIdTextBox.Text, out int productId) || productId <= 0 ||
                !int.TryParse(NewQuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                StatusTextBlock.Text = "Введите корректные ID товара и количество.";
                return;
            }

            CurrentSaleItems.Add(new SaleItemRequest { ProductId = productId, Quantity = quantity });
            SaleItemsDataGrid.Items.Refresh();

            // Очистка полей
            NewProductIdTextBox.Clear();
            NewQuantityTextBox.Clear();
            StatusTextBlock.Text = $"Товар ID {productId} добавлен в чек.";
        }

        private async void ProcessSale_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentSaleItems.Count == 0)
            {
                StatusTextBlock.Text = "Чек пуст. Добавьте товары.";
                return;
            }

            if (!int.TryParse(PharmacyIdTextBox.Text, out int pharmacyId) || pharmacyId <= 0 ||
                !decimal.TryParse(DiscountTextBox.Text, out decimal discount))
            {
                StatusTextBlock.Text = "Проверьте ID аптеки и скидку.";
                return;
            }

            StatusTextBlock.Text = "Обработка продажи...";

            var request = new SaleRequest
            {
                PharmacyId = pharmacyId,
                DiscountPercentage = discount,
                Items = CurrentSaleItems
                // ClientId в данном примере не используется, можно добавить 
                // логику поиска клиента по номеру карты/телефону.
            };

            var (saleId, error) = await _apiService.ProcessSaleAsync(request);

            if (saleId > 0)
            {
                MessageBox.Show($"Продажа успешно оформлена! ID чека: {saleId}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                StatusTextBlock.Text = $"Продажа оформлена. Чек ID: {saleId}";

                // Очистка чека
                CurrentSaleItems.Clear();
                SaleItemsDataGrid.Items.Refresh();
            }
            else
            {
                StatusTextBlock.Text = $"Ошибка: {error}";
            }
        }
    }
}