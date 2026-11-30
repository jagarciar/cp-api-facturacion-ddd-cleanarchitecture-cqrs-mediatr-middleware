using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain.Entities
{
    public class Order : Base
    {
        public string OrderNumber { get; private set; }
        public DateOnly Date { get; private set; }
        public OrderStatus Type { get; private set; }
        private readonly List<OrderItem> _orderItems = [];
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();
        public decimal TotalAmount { get; private set; }

        private Order() { } // For EF Core

        public Order(string orderNumber, DateOnly date, OrderStatus type, List<OrderItem> orderItems)
        {
            Validate(orderNumber, date, type, orderItems);
            OrderNumber = orderNumber.Trim();
            Date = date;
            Type = type;
            _orderItems.AddRange(orderItems);
            CalculateTotalAmount();
        }

        private void CalculateTotalAmount()
        {
            TotalAmount = _orderItems.Sum(
        item => item.Quantity * item.UnitPrice);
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
