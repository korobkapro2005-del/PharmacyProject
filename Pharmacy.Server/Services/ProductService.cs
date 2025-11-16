using Microsoft.EntityFrameworkCore;
using Pharmacy.Server.Data;
using Pharmacy.Server.DTOs.Products;
using Pharmacy.Server.Models;
using System.Linq;
using System.Collections.Generic;

namespace Pharmacy.Server.Services
{
    public class ProductService : IProductService
    {
        private readonly PharmacyDbContext _context;

        public ProductService(PharmacyDbContext context)
        {
            _context = context;
        }

        // =======================================================
        // РЕАЛИЗАЦИЯ ФИЛЬТРАЦИИ И ПОИСКА (Пункт 1 и 2)
        // =======================================================
        public async Task<IEnumerable<ProductListItemDto>> GetFilteredProductsAsync(
            string searchText,
            int? categoryId,
            int? substanceId,
            bool inStockOnly,
            int? symptomId,
            string manufacturerName)
        {
            // Начинаем запрос с базовой коллекции Products
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Manufacturer)
                .Include(p => p.ProductBatches) // Для расчета остатков
                .AsQueryable();

            // 1. ФИЛЬТРАЦИЯ ПО КАТЕГОРИИ
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryID == categoryId.Value);
            }

            // 2. ФИЛЬТРАЦИЯ ПО ДЕЙСТВУЮЩЕМУ ВЕЩЕСТВУ
            if (substanceId.HasValue)
            {
                // Используем связь "многие-ко-многим"
                query = query.Where(p => p.ActiveSubstances.Any(s => s.SubstanceID == substanceId.Value));
            }

            // 3. ФИЛЬТРАЦИЯ ПО ПРОИЗВОДИТЕЛЮ
            if (!string.IsNullOrWhiteSpace(manufacturerName))
            {
                query = query.Where(p => p.Manufacturer.ManufacturerName.Contains(manufacturerName));
            }

            // 4. ПОИСК ПО СИМПТОМУ
            if (symptomId.HasValue)
            {
                // Используем связь "многие-ко-многим"
                query = query.Where(p => p.Symptoms.Any(s => s.SymptomID == symptomId.Value));
            }


            // 5. ПОИСК ПО НАЗВАНИЮ / ОПИСАНИЮ
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(search) ||
                                         p.Description.ToLower().Contains(search));
            }

            // 6. ФИЛЬТРАЦИЯ ПО НАЛИЧИЮ
            if (inStockOnly)
            {
                // Проверяем, что хотя бы в одной партии есть товар
                query = query.Where(p => p.ProductBatches.Any(b => b.QuantityInStock > 0));
            }

            // Выполняем запрос к БД и трансформируем результат в DTO
            var products = await query
                .Select(p => new ProductListItemDto
                {
                    ProductId = p.ProductID,
                    Name = p.ProductName,
                    Category = p.Category.CategoryName,
                    Manufacturer = p.Manufacturer.ManufacturerName,
                    // Агрегированная функция: Минимальная цена
                    MinSalePrice = p.ProductBatches.Any() ? p.ProductBatches.Min(b => b.SalePrice) : 0,
                    // Агрегированная функция: Общее количество
                    TotalQuantity = p.ProductBatches.Sum(b => b.QuantityInStock)
                })
                .ToListAsync();

            return products;
        }

        // =======================================================
        // РЕАЛИЗАЦИЯ ДЕТАЛЬНОЙ ИНФОРМАЦИИ И НАЛИЧИЯ (Пункт 3 и 4)
        // =======================================================
        public async Task<ProductDetailsDto> GetProductDetailsAsync(int productId)
        {
            var product = await _context.Products
               .Where(p => p.ProductID == productId)
               .Include(p => p.Category)
               .Include(p => p.Manufacturer)
               .Include(p => p.ActiveSubstances) // Вещества
               .Include(p => p.Analogs) // Аналоги
               .Include(p => p.ProductBatches) // Для проверки наличия
                   .ThenInclude(b => b.Pharmacy) // Включаем информацию об аптеке
               .FirstOrDefaultAsync();

            if (product == null) return null;

            // Группируем остатки по аптекам
            var availability = product.ProductBatches
                .Where(b => b.QuantityInStock > 0)
                .GroupBy(b => b.Pharmacy)
                .Select(g => new AvailabilityDto
                {
                    PharmacyId = g.Key.PharmacyID,
                    Address = g.Key.Address,
                    Quantity = g.Sum(b => b.QuantityInStock) // Суммируем по партиям в одной аптеке
                })
                .ToList();

            // Маппинг в DTO
            var dto = new ProductDetailsDto
            {
                ProductId = product.ProductID,
                Name = product.ProductName,
                Description = product.Description,
                Instructions = product.Instructions,
                Contraindications = product.Contraindications,
                SideEffects = product.SideEffects,
                Category = product.Category.CategoryName,
                Manufacturer = product.Manufacturer.ManufacturerName,

                // Маппинг списков (многие-ко-многим)
                ActiveSubstances = product.ActiveSubstances.Select(s => s.SubstanceName).ToList(),
                Analogs = product.Analogs.Select(a => a.ProductName).ToList(),

                Availability = availability
            };

            return dto;
        }

        // =======================================================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ДЛЯ ФИЛЬТРОВ
        // =======================================================
        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<IEnumerable<ActiveSubstance>> GetAllSubstancesAsync()
        {
            return await _context.ActiveSubstances.ToListAsync();
        }
    }
}