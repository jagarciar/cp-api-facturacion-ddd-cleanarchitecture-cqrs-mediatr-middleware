using AutoMapper;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Interfaces;
using OrderManagement.Application.Queries;

namespace OrderManagement.Application.Handlers
{
    public class QueryGetOrderByIdHandler
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        public QueryGetOrderByIdHandler(IOrderRepository orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }
        public async Task<OrderResponse> Handle(QueryGetOrderById request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderById(request.Id, cancellationToken);
            if (order == null)
            {
                throw new ExceptionApplication($"Order with ID {request.Id} not found.");
            }
            return _mapper.Map<OrderResponse>(order);
        }
    }
}
