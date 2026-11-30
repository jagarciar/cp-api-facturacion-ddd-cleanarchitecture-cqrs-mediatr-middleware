using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrder(Order order, CancellationToken cancellationToken);
        Task<Order> UpdateOrder(Order order, CancellationToken cancellationToken);
        Task<Order?> GetOrderById(Guid id, CancellationToken cancellationToken);
        Task<List<Order>> GetAllOrders(CancellationToken cancellationToken);
    }
}
