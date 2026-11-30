using AutoMapper;
using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Application.Queries;

namespace OrderManagement.Application.Handlers
{
    public class QueryGetAllOrdersHandler : IRequestHandler<QueryGetAllOrders, List<OrderResponse>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public QueryGetAllOrdersHandler
            (
            IOrderRepository orderRepository,
            IMapper mapper
        )
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<List<OrderResponse>> Handle(QueryGetAllOrders request, CancellationToken cancellationToken)
        {
            var orders = await _orderRepository.GetAllOrdersAsync(cancellationToken);
            return _mapper.Map<List<OrderResponse>>(orders);
        }
    }
}
