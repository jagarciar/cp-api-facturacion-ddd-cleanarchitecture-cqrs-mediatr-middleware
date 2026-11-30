using AutoMapper;
using OrderManagement.Application.Commands;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Mappings
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<Domain.Entities.Order, DTOs.OrderResponse>()
    .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems.ToList()));
            CreateMap<Domain.Entities.OrderItem, DTOs.OrderItemResponse>();

            CreateMap<DTOs.OrderItemRequest, Domain.Entities.OrderItem>();

            CreateMap<CommandCreateOrder, Order>()
    .ConstructUsing(src => new Order(
        src.OrderNumber,
        src.Date,
        src.Status,
        src.OrderItems.Select(item =>
            new Domain.Entities.OrderItem(
                item.ProductId,
                item.Quantity,
                item.UnitPrice))
        .ToList()))
    .ForMember(dest => dest.OrderItems, opt => opt.Ignore());
        }
    }
}
