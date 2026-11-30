using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.ValueObjects;


namespace OrderManagement.Application.Commands
{
    public record CommandCreateOrder(
       string OrderNumber,
       DateOnly Date,
       OrderStatus Status,
       List<OrderItemRequest> OrderItems
    ) : IRequest<OrderResponse>;
}
