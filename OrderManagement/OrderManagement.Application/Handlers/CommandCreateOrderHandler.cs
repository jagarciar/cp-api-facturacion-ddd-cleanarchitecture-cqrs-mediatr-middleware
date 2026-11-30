using AutoMapper;
using MediatR;
using OrderManagement.Application.Commands;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Application.Handlers
{
    public class CommandCreateOrderHandler : IRequestHandler<CommandCreateOrder, OrderResponse>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public CommandCreateOrderHandler(IOrderRepository orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<OrderResponse> Handle(CommandCreateOrder request, CancellationToken cancellationToken)
        {
            var order = _mapper.Map<Domain.Entities.Order>(request);
            var createdOrder = await _orderRepository.CreateOrderAsync(order, cancellationToken);
            return _mapper.Map<OrderResponse>(createdOrder);
        }
    }
}
