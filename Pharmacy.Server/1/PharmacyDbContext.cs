using Microsoft.EntityFrameworkCore;
using Pharmacy.Server.Models;

namespace Pharmacy.Server.Data
{
    // Класс-контекст, "мост" между кодом C# и базой данных
    public class PharmacyDbContext : DbContext
    {
        // Конструктор для передачи параметров, включая строку подключения
        public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
            : base(options)
        {
        }

        // ====== Объявление коллекций (DbSet) для каждой таблицы ======
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<ActiveSubstance> ActiveSubstances { get; set; }
        public DbSet<Symptom> Symptoms { get; set; }
        public DbSet<Pharmacy.Server.Models.Pharmacy> Pharmacies { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBatch> ProductBatches { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<Return> Returns { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<SupplierOrder> SupplierOrders { get; set; }
        public DbSet<SupplierOrderItem> SupplierOrderItems { get; set; }

        // Эти сущности (связки) должны быть явно настроены ниже
        


        // ====== Конфигурация сложных связей (Fluent API) ======
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            


            // --- 4. ДОПОЛНИТЕЛЬНЫЕ НАСТРОЙКИ ---
            // Настройка маппинга для колонки Sale.TotalAmount (вычисляемая)
            modelBuilder.Entity<Sale>()
                .Ignore(s => s.TotalAmount);

            // Убедимся, что EF Core знает, что "Pharmacy" - это наша таблица
            modelBuilder.Entity<Pharmacy.Server.Models.Pharmacy>().ToTable("Pharmacies");


            // Вызов базовой реализации
            base.OnModelCreating(modelBuilder);
        }
    }
}