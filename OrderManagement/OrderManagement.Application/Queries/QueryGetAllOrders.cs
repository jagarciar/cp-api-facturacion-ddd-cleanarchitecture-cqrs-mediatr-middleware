using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Queries
{
    public record QueryGetAllOrders
    (
    ) : IRequest<List<OrderResponse>>;
}
