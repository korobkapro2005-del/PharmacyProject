using Microsoft.EntityFrameworkCore;
using Pharmacy.Server.Data;
using Pharmacy.Server.DTOs.Inventory;
using Pharmacy.Server.Models;
using Pharmacy.Server.Utils; // Для хэширования паролей
using Pharmacy.Server.DTOs.Analysis;
using Pharmacy.Server.DTOs.Users;

namespace Pharmacy.Server.Services
{
    public class AdminService : IAdminService
    {
        private readonly PharmacyDbContext _context;

        public AdminService(PharmacyDbContext context)
        {
            _context = context;
        }

        // =======================================================
        // 1. УПРАВЛЕНИЕ ТОВАРНЫМИ ПОЗИЦИЯМИ (Пункт 11)
        // =======================================================
        // Здесь используется сложный алгоритм обновления связей Многие-ко-Многим.
        // EF Core требует очистки старых связей и добавления новых.

        public async Task<int> CreateProductAsync(ProductManagementDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                CategoryID = dto.CategoryID,
                ManufacturerID = dto.ManufacturerID,
                Description = dto.Description,
                Instructions = dto.Instructions,
                Contraindications = dto.Contraindications,
                SideEffects = dto.SideEffects,
                ActiveSubstances = new List<ActiveSubstance>(),
                Symptoms = new List<Symptom>(),
                Analogs = new List<Product>()
            };

            // Добавляем новые связи
            await AddProductRelations(product, dto);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product.ProductID;
        }

        public async Task UpdateProductAsync(int productId, ProductManagementDto dto)
        {
            var product = await _context.Products
                .Include(p => p.ActiveSubstances)
                .Include(p => p.Symptoms)
                .Include(p => p.Analogs)
                .FirstOrDefaultAsync(p => p.ProductID == productId);

            if (product == null) throw new KeyNotFoundException("Товар не найден.");

            // Обновляем основные поля
            product.ProductName = dto.ProductName;
            product.CategoryID = dto.CategoryID;
            product.ManufacturerID = dto.ManufacturerID;
            product.Description = dto.Description;
            product.Instructions = dto.Instructions;
            product.Contraindications = dto.Contraindications;
            product.SideEffects = dto.SideEffects;

            // Обновляем связи Многие-ко-Многим
            await UpdateProductRelations(product, dto);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) throw new KeyNotFoundException("Товар не найден.");

            // EF Core автоматически удалит записи в таблицах-связках 
            // (ProductActiveSubstances, ProductSymptoms), если в DbContext 
            // настроено каскадное удаление.

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        // Вспомогательный метод для обновления связей (Многие-ко-Многим)
        private async Task UpdateProductRelations(Product product, ProductManagementDto dto)
        {
            // Очистка старых связей
            product.ActiveSubstances.Clear();
            product.Symptoms.Clear();
            product.Analogs.Clear();

            // Добавление новых связей
            await AddProductRelations(product, dto);
        }

        private async Task AddProductRelations(Product product, ProductManagementDto dto)
        {
            // Вещества
            var substances = await _context.ActiveSubstances
                .Where(s => dto.SubstanceIDs.Contains(s.SubstanceID))
                .ToListAsync();
            product.ActiveSubstances = substances;

            // Симптомы
            var symptoms = await _context.Symptoms
                .Where(s => dto.SymptomIDs.Contains(s.SymptomID))
                .ToListAsync();
            product.Symptoms = symptoms;

            // Аналоги
            var analogs = await _context.Products
                .Where(p => dto.AnalogProductIDs.Contains(p.ProductID) && p.ProductID != product.ProductID)
                .ToListAsync();
            // Нам нужно обрабатывать обе стороны связи Analog/AnalogOf
            // EF Core часто требует явного добавления только в одну сторону (Analogs), 
            // но для корректного маппинга мы загружаем оба списка.
            foreach (var analog in analogs)
            {
                if (!product.Analogs.Contains(analog))
                {
                    product.Analogs.Add(analog);
                }
            }
        }

        // =======================================================
        // 2. РЕГИСТРАЦИЯ НОВЫХ ПАРТИЙ (Пункт 12)
        // =======================================================
        public async Task<int> RegisterBatchAsync(BatchRegistrationDto dto)
        {
            var batch = new ProductBatch
            {
                ProductID = dto.ProductID,
                PharmacyID = dto.PharmacyID,
                BatchNumber = dto.BatchNumber,
                ExpiryDate = dto.ExpiryDate,
                QuantityInStock = dto.QuantityInStock,
                PurchasePrice = dto.PurchasePrice,
                SalePrice = dto.SalePrice,
                RegistrationDate = DateTime.UtcNow
            };

            _context.ProductBatches.Add(batch);
            await _context.SaveChangesAsync();
            return batch.BatchID;
        }

        // =======================================================
        // 3. СПИСАНИЕ ПРОСРОЧЕННЫХ ТОВАРОВ (Пункт 13)
        // =======================================================
        // Алгоритм удаления (Пункт 3.2): Удаление партий и обновление остатков.
        public async Task<int> DisposeExpiredBatchesAsync()
        {
            var expiredDate = DateTime.Today; // Сравниваем с текущей датой

            // Находим все партии, у которых ExpiryDate меньше текущей даты
            var expiredBatches = await _context.ProductBatches
                .Where(b => b.ExpiryDate < expiredDate)
                .ToListAsync();

            if (!expiredBatches.Any())
            {
                return 0; // Нет просроченных товаров
            }

            int totalDisposedQuantity = expiredBatches.Sum(b => b.QuantityInStock);

            // Удаляем или списываем (в данном случае, просто удаляем из инвентаря)
            _context.ProductBatches.RemoveRange(expiredBatches);

            // В реальной системе нужно создать отдельную таблицу "Disposals" 
            // для отслеживания списаний, но для этого проекта достаточно удаления.

            await _context.SaveChangesAsync();

            return totalDisposedQuantity;
        }

        // =======================================================
        // 4. ФОРМИРОВАНИЕ ЗАКАЗОВ ПОСТАВЩИКАМ (Пункт 14)
        // =======================================================
        public async Task<int> CreateSupplierOrderAsync(List<SupplierOrderItemDto> items, int adminId, string supplierName)
        {
            if (items == null || !items.Any())
            {
                throw new ArgumentException("Заказ не может быть пустым.");
            }

            var order = new SupplierOrder
            {
                UserID = adminId,
                SupplierName = supplierName,
                OrderDate = DateTime.UtcNow,
                Status = "Pending"
            };

            // Создаем позиции заказа
            order.OrderItems = items.Select(item => new SupplierOrderItem
            {
                ProductID = item.ProductID,
                QuantityOrdered = item.QuantityOrdered
            }).ToList();

            _context.SupplierOrders.Add(order);
            await _context.SaveChangesAsync();
            return order.OrderID;
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.SupplierOrders.FindAsync(orderId);
            if (order == null) throw new KeyNotFoundException("Заказ не найден.");

            // Проверка допустимых статусов (Pending, Completed, Cancelled)
            if (new[] { "Pending", "Completed", "Cancelled" }.Contains(status))
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentException("Недопустимый статус заказа.");
            }
        }

        public async Task<IEnumerable<AbcAnalysisResultDto>> PerformAbcAnalysisAsync(DateTime startDate, DateTime endDate)
        {
            // 1. Получаем общие продажи по каждому товару
            var productSales = await _context.SaleItems
                .Include(si => si.Sale)
                .Include(si => si.Batch)
                    .ThenInclude(b => b.Product)
                // Фильтруем продажи по периоду
                .Where(si => si.Sale.SaleDate >= startDate && si.Sale.SaleDate <= endDate)
                .GroupBy(si => si.Batch.Product)
                .Select(g => new
                {
                    Product = g.Key,
                    // Сумма продаж = QuantitySold * PriceAtSale
                    TotalSalesValue = g.Sum(si => si.QuantitySold * si.PriceAtSale)
                })
                .OrderByDescending(x => x.TotalSalesValue) // Сортируем по убыванию суммы
                .ToListAsync();

            if (!productSales.Any())
            {
                return Enumerable.Empty<AbcAnalysisResultDto>();
            }

            // 2. Рассчитываем общую выручку
            decimal grandTotal = productSales.Sum(x => x.TotalSalesValue);
            decimal cumulativePercentage = 0;

            var results = new List<AbcAnalysisResultDto>();

            // 3. Выполняем ABC-анализ (основной алгоритм)
            foreach (var item in productSales)
            {
                // Процент от общей выручки
                decimal percentage = (item.TotalSalesValue / grandTotal) * 100;
                cumulativePercentage += percentage;

                string group;
                if (cumulativePercentage <= 80) // 80% выручки
                {
                    group = "A";
                }
                else if (cumulativePercentage <= 95) // 80% + 15% = 95% выручки
                {
                    group = "B";
                }
                else // Оставшиеся 5%
                {
                    group = "C";
                }

                results.Add(new AbcAnalysisResultDto
                {
                    ProductId = item.Product.ProductID,
                    ProductName = item.Product.ProductName,
                    TotalSalesValue = item.TotalSalesValue,
                    CumulativeSalesPercentage = cumulativePercentage,
                    Group = group
                });
            }

            return results;
        }

        // =======================================================
        // 5. АНАЛИЗ ПРОДАЖ ПО ПЕРИОДАМ (Пункт 16)
        // =======================================================
        public async Task<IEnumerable<SalesSummaryDto>> GetSalesAnalysisAsync(DateTime startDate, DateTime endDate)
        {
            // Получаем все продажи (чеки) за период
            var sales = await _context.Sales
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Batch)
                        .ThenInclude(b => b.Product)
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
                .ToListAsync();

            if (!sales.Any())
            {
                return new[] { new SalesSummaryDto { PeriodStart = startDate, PeriodEnd = endDate } };
            }

            // 1. Сводные данные
            var totalRevenue = sales.Sum(s => s.TotalAmount);
            var totalDiscount = sales.Sum(s => s.DiscountApplied);
            var totalTransactions = sales.Count;
            var totalFinalAmount = totalRevenue - totalDiscount;

            // 2. Расчет проданных позиций (для TopProducts)
            var allItemsSold = sales
                .SelectMany(s => s.SaleItems)
                .ToList();

            var totalItemsSold = allItemsSold.Sum(si => si.QuantitySold);

            // 3. Топ-5 самых продаваемых товаров
            var topProducts = allItemsSold
                .GroupBy(si => si.Batch.Product)
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.ProductID,
                    ProductName = g.Key.ProductName,
                    QuantitySold = g.Sum(si => si.QuantitySold),
                    SalesValue = g.Sum(si => si.QuantitySold * si.PriceAtSale)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(5)
                .ToList();

            var summary = new SalesSummaryDto
            {
                PeriodStart = startDate,
                PeriodEnd = endDate,
                TotalRevenue = totalFinalAmount, // Итоговая сумма после скидок
                TotalDiscount = totalDiscount,
                TotalTransactions = totalTransactions,
                TotalItemsSold = totalItemsSold,
                AverageCheck = totalTransactions > 0 ? totalFinalAmount / totalTransactions : 0,
                TopProducts = topProducts
            };

            // Возвращаем результат в виде коллекции (для совместимости с интерфейсом, хотя тут один элемент)
            return new[] { summary };
        }

        public async Task<User> CreateUserAsync(UserRegistrationDto dto)
        {
            // Проверка на уникальность логина
            var exists = await _context.Users.AnyAsync(u => u.Username == dto.Username);
            if (exists)
            {
                throw new InvalidOperationException($"Пользователь с логином '{dto.Username}' уже существует.");
            }

            // 1. Хэширование пароля
            var hashedPassword = SecurityHelper.HashPassword(dto.Password); // <--- Алгоритм добавления

            // 2. Создание новой записи
            var newUser = new User
            {
                Username = dto.Username,
                PasswordHash = hashedPassword,
                FullName = dto.FullName,
                RoleID = dto.RoleID,
                IsActive = dto.IsActive
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }

        public async Task UpdateUserRoleAsync(int userId, int newRoleId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("Пользователь не найден.");
            }

            // Проверка, что роль существует
            var roleExists = await _context.Roles.AnyAsync(r => r.RoleID == newRoleId);
            if (!roleExists)
            {
                throw new KeyNotFoundException($"Роль с ID {newRoleId} не найдена.");
            }

            // Обновление роли
            user.RoleID = newRoleId;
            await _context.SaveChangesAsync();
        }

        // Вспомогательный метод для получения списка пользователей (для клиента WPF)
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Role)
                .ToListAsync();
        }
        // Новый метод для получения списка ролей
        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _context.Roles.ToListAsync();
        }

    }
}