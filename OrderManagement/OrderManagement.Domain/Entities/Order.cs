using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain.Entities
{
    public class Order : Base
    {
        public string OrderNumber { get; private set; }
        public DateOnly Date { get; private set; }
        public OrderType Type { get; private set; }
        public List<OrderItem> OrderItems { get; private set; }
        public decimal TotalAmount { get; private set; }

        private Order() { } // For EF Core

        public Order(string orderNumber, DateOnly date, OrderType type, List<OrderItem> orderItems)
        {
            Validate(orderNumber, date, type, orderItems);
            OrderNumber = orderNumber.Trim();
            Date = date;
            Type = type;
            OrderItems = orderItems;
            TotalAmount = CalculateTotalAmount();
        }

        private decimal CalculateTotalAmount()
        {
            decimal total = 0;
            foreach (var item in OrderItems)
            {
                total += item.Quantity * item.UnitPrice;
            }
            return total;
        }

        private void Validate(string orderNumber, DateOnly date, OrderType type, List<OrderItem> orderItems)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                throw new ExceptionDomain("OrderNumber cannot be empty.");
            if (orderItems == null || orderItems.Count == 0)
                throw new ExceptionDomain("Order must have at least one OrderItem.");
            if(!Enum.IsDefined(typeof(OrderType), type))
                throw new ExceptionDomain("Invalid OrderType.");
        }

    }
}
