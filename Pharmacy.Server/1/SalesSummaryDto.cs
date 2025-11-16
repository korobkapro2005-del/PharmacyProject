using System;

namespace Pharmacy.Server.DTOs.Analysis
{
    // Сводный отчет по продажам за период
    public class SalesSummaryDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalDiscount { get; set; }
        public int TotalTransactions { get; set; }
        public int TotalItemsSold { get; set; }
        public decimal AverageCheck { get; set; }
        public List<TopProductDto> TopProducts { get; set; } // Топ-5 самых продаваемых
    }

    public class TopProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int QuantitySold { get; set; }
        public decimal SalesValue { get; set; }
    }
}