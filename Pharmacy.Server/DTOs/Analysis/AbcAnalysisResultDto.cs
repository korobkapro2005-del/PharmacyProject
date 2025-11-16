namespace Pharmacy.Server.DTOs.Analysis
{
    // Результат ABC-анализа для одного товара
    public class AbcAnalysisResultDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal TotalSalesValue { get; set; } // Общая сумма продаж за период
        public decimal CumulativeSalesPercentage { get; set; } // Накопленный процент
        public string Group { get; set; } // Группа A, B или C
    }
}