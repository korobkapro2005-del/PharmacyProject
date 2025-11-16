namespace Pharmacy.Server.DTOs.Inventory
{
    public class SupplierOrderRequest
    {
        public string SupplierName { get; set; }
        public List<SupplierOrderItemDto> Items { get; set; }
    }
}