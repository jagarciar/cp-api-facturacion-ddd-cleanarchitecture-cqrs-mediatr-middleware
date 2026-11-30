using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Queries
{
    public record QueryGetOrderById
    (
       Guid Id
    ) : IRequest<OrderResponse>;
}
