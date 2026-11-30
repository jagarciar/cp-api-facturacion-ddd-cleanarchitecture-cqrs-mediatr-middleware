using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.Entities
{
    public class OrderItem : Base
    {
        public Guid OrderId { get; private set; }
        public Guid ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }

        private OrderItem() { } // For EF Core

        public OrderItem(Guid orderId, Guid productId, int quantity, decimal unitPrice)
        {
            Validate(orderId, productId, quantity, unitPrice);
            OrderId = orderId;
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        private void Validate(Guid orderId, Guid productId, int quantity, decimal unitPrice)
        {
            if (orderId == Guid.Empty)
                throw new ExceptionDomain("OrderId cannot be empty.");
            if (productId == Guid.Empty)
                throw new ExceptionDomain("ProductId cannot be empty.");
            if (quantity <= 0)
                throw new ExceptionDomain("Quantity must be greater than zero.");
            if (unitPrice < 0)
                throw new ExceptionDomain("UnitPrice cannot be negative.");
        }
    }
}
