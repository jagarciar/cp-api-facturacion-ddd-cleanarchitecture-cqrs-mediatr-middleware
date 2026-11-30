using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain.Entities
{
    public class Order : Base
    {
        public string OrderNumber { get; private set; }
        public DateOnly Date { get; private set; }
        public OrderStatus Status { get; private set; }
        private readonly List<OrderItem> _orderItems = [];
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();
        public decimal TotalAmount { get; private set; }

        private Order() { } // For EF Core

        public Order(string orderNumber, DateOnly date, OrderStatus status, List<OrderItem> orderItems)
        {
            Validate(orderNumber, date, status, orderItems);
            OrderNumber = orderNumber.Trim();
            Date = date;
            Status = status;
            _orderItems.AddRange(orderItems);
            CalculateTotalAmount();
        }

        public void UpdateStatus(OrderStatus status)
        {
            if(!Enum.IsDefined(typeof(OrderStatus), status))
                throw new ExceptionDomain("Invalid OrderStatus.");
            Status = status;
        }

        private void CalculateTotalAmount()
        {
            TotalAmount = _orderItems.Sum(item => item.Quantity * item.UnitPrice);
        }

        private void Validate(string orderNumber, DateOnly date, OrderStatus type, List<OrderItem> orderItems)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                throw new ExceptionDomain("OrderNumber cannot be empty.");
            if (orderItems == null || orderItems.Count == 0)
                throw new ExceptionDomain("Order must have at least one OrderItem.");
            if(!Enum.IsDefined(typeof(OrderStatus), type))
                throw new ExceptionDomain("Invalid OrderType.");
        }

    }
}
