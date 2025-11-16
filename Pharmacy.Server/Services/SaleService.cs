using Microsoft.EntityFrameworkCore;
using Pharmacy.Server.Data;
using Pharmacy.Server.DTOs.Sales;
using Pharmacy.Server.Models;
using System.Collections.Generic;

namespace Pharmacy.Server.Services
{
    public class SaleService : ISaleService
    {
        private readonly PharmacyDbContext _context;

        public SaleService(PharmacyDbContext context)
        {
            _context = context;
        }

        // =======================================================
        // АЛГОРИТМ РАСЧЕТА И ОФОРМЛЕНИЕ ПРОДАЖИ (Пункт 7)
        // =======================================================
        public async Task<int> ProcessSaleAsync(SaleRequest request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                throw new ArgumentException("Список товаров не может быть пустым.");
            }

            // 1. Создание заголовка продажи (Чек)
            var sale = new Sale
            {
                UserID = request.UserId,
                PharmacyID = request.PharmacyId,
                SaleDate = DateTime.UtcNow,
                TotalAmount = 0, // Будет рассчитана позже
                DiscountApplied = 0 // Будет рассчитана позже
            };

            await _context.Sales.AddAsync(sale);

            decimal totalAmount = 0;
            var saleItems = new List<SaleItem>();

            // 2. Обработка каждой позиции в чеке
            foreach (var itemRequest in request.Items)
            {
                var remainingQuantityToSell = itemRequest.Quantity;

                // Проверяем, что запрашиваемое количество положительное
                if (remainingQuantityToSell <= 0) continue;

                // 3. АЛГОРИТМ FIFO: Выбор партий
                // Запрос партий: Фильтруем по ProductID, PharmacyID, QuantityInStock > 0
                // и СОРТИРУЕМ по ExpiryDate (самая старая дата - первая)
                var batches = await _context.ProductBatches
                    .Where(b => b.ProductID == itemRequest.ProductId &&
                                b.PharmacyID == request.PharmacyId &&
                                b.QuantityInStock > 0)
                    .OrderBy(b => b.ExpiryDate) // <--- FIFO по сроку годности
                    .ToListAsync();

                // 4. Проверка на достаточность товара в наличии
                var totalAvailable = batches.Sum(b => b.QuantityInStock);
                if (totalAvailable < itemRequest.Quantity)
                {
                    // В реальном приложении это исключение должно быть обработано,
                    // и клиенту нужно вернуть, какого товара не хватает.
                    throw new InvalidOperationException($"Недостаточно товара (ID: {itemRequest.ProductId}). В наличии {totalAvailable}, запрашивается {itemRequest.Quantity}.");
                }

                // 5. Распределение продажи по партиям (Списание)
                foreach (var batch in batches)
                {
                    if (remainingQuantityToSell <= 0) break; // Продажа закрыта

                    // Сколько единиц мы можем взять из этой партии
                    var quantityFromBatch = Math.Min(remainingQuantityToSell, batch.QuantityInStock);

                    // Создаем позицию в чеке (SaleItem)
                    var saleItem = new SaleItem
                    {
                        Sale = sale,
                        BatchID = batch.BatchID,
                        QuantitySold = quantityFromBatch,
                        PriceAtSale = batch.SalePrice // Фиксируем цену продажи
                    };
                    saleItems.Add(saleItem);

                    // Обновляем остаток в партии
                    batch.QuantityInStock -= quantityFromBatch;

                    // Обновляем общую сумму чека
                    totalAmount += quantityFromBatch * batch.SalePrice;

                    // Обновляем оставшееся количество для продажи
                    remainingQuantityToSell -= quantityFromBatch;
                }
            }

            // 6. Расчет скидки и итоговой суммы
            // Упрощенная логика скидки (например, 5% для постоянных клиентов)
            decimal discountRate = request.ApplyLoyaltyDiscount ? 0.05m : 0m;
            decimal discountValue = totalAmount * discountRate;

            // Обновляем заголовок чека
            sale.TotalAmount = totalAmount;
            sale.DiscountApplied = discountValue;

            // 7. Сохранение изменений
            _context.SaleItems.AddRange(saleItems);

            await _context.SaveChangesAsync();

            return sale.SaleID; // Возвращаем ID созданной продажи для печати чека
        }

        // =======================================================
        // РЕАЛИЗАЦИЯ ВОЗВРАТА ТОВАРА (Пункт 8)
        // =======================================================
        public async Task<bool> ProcessReturnAsync(int saleItemId, int quantityReturned, string reason, int userId)
        {
            if (quantityReturned <= 0)
            {
                throw new ArgumentException("Количество возврата должно быть положительным.");
            }

            // Находим позицию продажи и партию, из которой был продан товар
            var saleItem = await _context.SaleItems
                .Include(si => si.Returns)
                .Include(si => si.Batch)
                .FirstOrDefaultAsync(si => si.SaleItemID == saleItemId);

            if (saleItem == null) return false;

            // Проверка: сколько было продано, сколько уже возвращено
            var totalSold = saleItem.QuantitySold;
            var totalReturned = saleItem.Returns.Sum(r => r.QuantityReturned);
            var maxReturnable = totalSold - totalReturned;

            if (quantityReturned > maxReturnable)
            {
                throw new InvalidOperationException($"Можно вернуть только {maxReturnable} из этой позиции.");
            }

            // 1. Создание записи о возврате
            var newReturn = new Return
            {
                SaleItemID = saleItemId,
                UserID = userId,
                ReturnDate = DateTime.UtcNow,
                QuantityReturned = quantityReturned,
                Reason = reason
            };
            await _context.Returns.AddAsync(newReturn);

            // 2. Увеличение остатка в партии (возвращаем на склад)
            // Мы возвращаем товар в ту же партию, из которой он был продан.
            var batch = saleItem.Batch;
            batch.QuantityInStock += quantityReturned;

            // 3. Обновление БД
            await _context.SaveChangesAsync();

            return true;
        }

        // =======================================================
        // РЕАЛИЗАЦИЯ РЕЗЕРВИРОВАНИЯ ТОВАРА (Пункт 9)
        // =======================================================
        public async Task<int> CreateReservationAsync(ReservationRequest request, int userId)
        {
            if (request.QuantityReserved <= 0)
            {
                throw new ArgumentException("Количество для резервирования должно быть положительным.");
            }

            // 1. Проверка наличия
            var totalAvailable = await _context.ProductBatches
                .Where(b => b.ProductID == request.ProductId && b.PharmacyID == request.PharmacyId)
                .SumAsync(b => b.QuantityInStock);

            if (totalAvailable < request.QuantityReserved)
            {
                throw new InvalidOperationException($"Недостаточно товара (ID: {request.ProductId}). В наличии {totalAvailable}, запрашивается {request.QuantityReserved}.");
            }

            // 2. Создание записи о резерве
            var reservation = new Reservation
            {
                ProductID = request.ProductId,
                PharmacyID = request.PharmacyId,
                UserID = userId, // Фармацевт, который оформил
                CustomerName = request.CustomerName,
                QuantityReserved = request.QuantityReserved,
                ReservationDate = DateTime.UtcNow,
                ReservationExpiryDate = DateTime.UtcNow.AddDays(request.ExpiryDays), // Установка срока резерва
                IsFulfilled = false
            };

            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();

            // В реальной системе здесь должна быть логика уменьшения остатков
            // для "замораживания" товара. Для упрощения курсовой работы мы
            // пока полагаемся только на запись в таблице Reservations.

            return reservation.ReservationID;
        }

        public async Task<bool> FulfillReservationAsync(int reservationId, int userId)
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.ReservationID == reservationId && !r.IsFulfilled);

            if (reservation == null) return false;

            // Помечаем резерв как исполненный
            reservation.IsFulfilled = true;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelReservationAsync(int reservationId, int userId)
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.ReservationID == reservationId && !r.IsFulfilled);

            if (reservation == null) return false;

            // Помечаем резерв как закрытый (отмененный)
            reservation.IsFulfilled = true; // Используем IsFulfilled=true для обозначения неактивного резерва

            await _context.SaveChangesAsync();
            return true;
        }

        // =======================================================
        // ПРОСМОТР ОСТАТКОВ ПО ПАРТИЯМ (Пункт 10)
        // =======================================================
        // DTO для просмотра остатков
        

        public async Task<IEnumerable<BatchBalanceDto>> GetBatchBalancesAsync(int? pharmacyId = null)
        {
            var query = _context.ProductBatches
                .Include(b => b.Product)
                .Include(b => b.Pharmacy)
                .Where(b => b.QuantityInStock > 0) // Только те, что в наличии
                .AsQueryable();

            if (pharmacyId.HasValue)
            {
                query = query.Where(b => b.PharmacyID == pharmacyId.Value);
            }

            // Сортировка по Product Name и ExpiryDate
            var balances = await query
                .OrderBy(b => b.Product.ProductName)
                .ThenBy(b => b.ExpiryDate)
                .Select(b => new BatchBalanceDto
                {
                    BatchID = b.BatchID,
                    ProductName = b.Product.ProductName,
                    PharmacyAddress = b.Pharmacy.Address,
                    BatchNumber = b.BatchNumber,
                    ExpiryDate = b.ExpiryDate,
                    QuantityInStock = b.QuantityInStock,
                    SalePrice = b.SalePrice
                })
                .ToListAsync();

            return balances;
        }
    }
}