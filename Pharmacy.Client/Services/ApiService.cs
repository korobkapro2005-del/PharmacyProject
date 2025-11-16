using Pharmacy.Client.DTOs;
using System.Net.Http;
using Pharmacy.Client.DTOs.Analysis; // <--- Необходим для аналитических DTO
using Pharmacy.Client.DTOs.Inventory; // <--- Необходим для BatchRegistrationDto
using System;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Web;

namespace Pharmacy.Client.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ApiSettings _apiSettings;
        private readonly AuthStore _authStore;

        public ApiService(HttpClient httpClient, ApiSettings apiSettings, AuthStore authStore)
        {
            _apiSettings = apiSettings;
            _authStore = authStore;

            // Настройка HttpClient
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(_apiSettings.BaseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // Вспомогательный метод: Установка токена
        private void SetAuthorizationHeader()
        {
            if (_authStore.IsLoggedIn)
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _authStore.CurrentToken);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }

        // =======================================================
        // АУТЕНТИФИКАЦИЯ
        // =======================================================
        // Соответствует POST /api/Auth/login
        public async Task<AuthResponse> LoginAsync(string username, string password)
        {
            var request = new { Username = username, Password = password };

            var response = await _httpClient.PostAsJsonAsync("Auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
                // Сохраняем токен и данные пользователя
                _authStore.Login(authResponse);
                return authResponse;
            }

            return null;
        }

        // =======================================================
        // ПРИМЕР ЗАПРОСА К ЗАЩИЩЕННОМУ МЕТОДУ (Например, для Администратора)
        // =======================================================
        

        public async Task<List<ProductListItemDto>> GetFilteredProductsAsync(
            string searchText = null, int? categoryId = null, int? substanceId = null,
            bool inStockOnly = false, int? symptomId = null, string manufacturerName = null)
        {
            // Строим строку запроса (query string)
            var query = HttpUtility.ParseQueryString(string.Empty);

            if (!string.IsNullOrWhiteSpace(searchText)) query["searchText"] = searchText;
            if (categoryId.HasValue) query["categoryId"] = categoryId.Value.ToString();
            if (substanceId.HasValue) query["substanceId"] = substanceId.Value.ToString();
            if (inStockOnly) query["inStockOnly"] = inStockOnly.ToString();
            // ... Добавьте остальные фильтры по необходимости

            string queryString = query.ToString();
            string requestUrl = $"Product/catalog?{queryString}";

            var response = await _httpClient.GetAsync(requestUrl);

            if (response.IsSuccessStatusCode)
            {
                // Десериализация списка товаров
                var products = await response.Content.ReadFromJsonAsync<List<ProductListItemDto>>();
                return products ?? new List<ProductListItemDto>();
            }

            // В случае ошибки возвращаем пустой список
            return new List<ProductListItemDto>();
        }

        public async Task<(int SaleId, string Error)> ProcessSaleAsync(SaleRequest request)
        {
            SetAuthorizationHeader(); // Требуется авторизация Фармацевта

            var response = await _httpClient.PostAsJsonAsync("Sale", request);

            if (response.IsSuccessStatusCode)
            {
                // Сервер возвращает JSON с SaleId
                var content = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
                if (content != null && content.TryGetValue("saleId", out int saleId))
                {
                    return (saleId, null);
                }
            }

            // Обработка ошибок (недостаток товара, неверный формат)
            string error = "Ошибка сервера.";
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                error = await response.Content.ReadAsStringAsync(); // Читаем сообщение об ошибке (например, о нехватке FIFO)
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized || response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                error = "Недостаточно прав для выполнения операции (требуется Фармацевт).";
            }

            return (0, error);
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            SetAuthorizationHeader();
            var response = await _httpClient.GetAsync("Admin/users");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<UserDto>>();
            }
            return new List<UserDto>();
        }

        public async Task<bool> UpdateUserRoleAsync(int userId, int roleId)
        {
            SetAuthorizationHeader();
            // PUT /api/Admin/user/role/{id}?roleId=...
            var response = await _httpClient.PutAsync($"Admin/user/role/{userId}?roleId={roleId}", null);
            return response.IsSuccessStatusCode;
        }

        // =======================================================
        // АДМИНИСТРАТОР: ИНВЕНТАРЬ И ПАРТИИ (Пункт 12, 13)
        // =======================================================
        public async Task<int?> RegisterBatchAsync(BatchRegistrationDto dto)
        {
            SetAuthorizationHeader();
            var response = await _httpClient.PostAsJsonAsync("Admin/batch", dto);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
                if (content != null && content.TryGetValue("batchId", out object batchIdValue) && batchIdValue != null)
                {
                    // Исправление: Безопасное преобразование устраняет CS0165
                    return (int)Convert.ChangeType(batchIdValue, typeof(int));
                }
            }
            // Здесь переменная batchId не используется, ошибка CS0165 устранена
            return null;
        }

        public async Task<(int DisposedCount, string Error)> DisposeExpiredBatchesAsync()
        {
            SetAuthorizationHeader();
            var response = await _httpClient.PostAsync("Admin/dispose-expired", null);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
                if (content != null && content.ContainsKey("disposedCount"))
                {
                    // В ASP.NET Core JSON-десериализатор может вернуть int или long, 
                    // для WPF-клиента лучше получить как int.
                    return ((int)Convert.ChangeType(content["disposedCount"], typeof(int)), null);
                }
            }
            return (0, await response.Content.ReadAsStringAsync());
        }

        // =======================================================
        // АДМИНИСТРАТОР: АНАЛИТИКА (Пункт 15, 16)
        // =======================================================
        public async Task<List<AbcAnalysisResultDto>> PerformAbcAnalysisAsync(DateTime start, DateTime end)
        {
            SetAuthorizationHeader();
            string url = $"Admin/analysis/abc?startDate={start:yyyy-MM-dd}&endDate={end:yyyy-MM-dd}";
            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<AbcAnalysisResultDto>>();
            }
            return new List<AbcAnalysisResultDto>();
        }

        public async Task<SalesSummaryDto> GetSalesAnalysisAsync(DateTime start, DateTime end)
        {
            SetAuthorizationHeader();
            string url = $"Admin/analysis/sales?startDate={start:yyyy-MM-dd}&endDate={end:yyyy-MM-dd}";
            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<SalesSummaryDto>();
            }
            return null;
        }
        // ... (Здесь будут другие методы для Product, Sale, Admin) ...
    }
}