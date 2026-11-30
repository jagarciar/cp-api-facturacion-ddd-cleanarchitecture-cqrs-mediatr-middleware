using AutoMapper;
using MediatR;
using OrderManagement.Application.Commands;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Application.Handlers
{
    public class CommandUpdateStatusOrderHandler : IRequestHandler<CommandUpdateStatusOrder, OrderResponse>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public CommandUpdateStatusOrderHandler(IOrderRepository orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<OrderResponse> Handle(CommandUpdateStatusOrder request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderByIdAsync(request.Id, cancellationToken);
            if(order == null)
            {
                throw new ExceptionApplication($"Order with ID {request.Id} not found.");
            }
            order.UpdateStatus(request.Status);
            var updatedOrder = await _orderRepository.UpdateOrderAsync(order, cancellationToken);
            return _mapper.Map<OrderResponse>(updatedOrder);
        }
    }
}
