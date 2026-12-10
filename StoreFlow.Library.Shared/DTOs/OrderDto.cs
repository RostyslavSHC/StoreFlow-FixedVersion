namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateOrderDto
    {
        public string OrderNumber { get; set; } = string.Empty;
        public int? CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ReturnReason { get; set; }
        public bool IsDefectiveReturn { get; set; }
    }

    public partial class UpdateOrderDto : CreateOrderDto
    {
        public int OrderId { get; set; }
    }

    public partial class OrderDto : UpdateOrderDto
    {
        public string CustomerName { get; set; } = string.Empty;
        public CustomerDto? Customer { get; set; }
    }
}
