using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Application.Commands
{
    public record CommandUpdateStatusOrder
    (
        Guid Id,
        OrderStatus Status
    ) : IRequest<OrderResponse>;
}
