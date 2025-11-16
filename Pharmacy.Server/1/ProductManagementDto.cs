using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Server.DTOs.Inventory
{
    // DTO для добавления/редактирования основного товара
    public class ProductManagementDto
    {
        public int ProductID { get; set; }

        [Required]
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public int ManufacturerID { get; set; }
        public string Description { get; set; }
        public string Instructions { get; set; }
        public string Contraindications { get; set; }
        public string SideEffects { get; set; }

        // Для связей многие-ко-многим (обновляем списком ID)
        public List<int> SubstanceIDs { get; set; } = new List<int>();
        public List<int> SymptomIDs { get; set; } = new List<int>();
        public List<int> AnalogProductIDs { get; set; } = new List<int>();
    }
}