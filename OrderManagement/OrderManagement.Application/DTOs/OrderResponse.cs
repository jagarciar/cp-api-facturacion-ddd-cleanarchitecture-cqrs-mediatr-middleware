using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Application.DTOs
{
    public class OrderResponse
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; }
        public DateOnly Date { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItemResponse> OrderItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
