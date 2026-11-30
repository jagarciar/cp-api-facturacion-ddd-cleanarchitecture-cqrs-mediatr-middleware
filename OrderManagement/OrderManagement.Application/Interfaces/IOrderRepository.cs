using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken);
        Task<Order> UpdateOrderAsync(Order order, CancellationToken cancellationToken);
        Task<Order?> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<Order>> GetAllOrdersAsync(CancellationToken cancellationToken);
    }
}
