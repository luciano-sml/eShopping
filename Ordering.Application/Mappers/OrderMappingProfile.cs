using AutoMapper;
//using EventBus.Messages.Events;
using Ordering.Application.Commands;
using Ordering.Application.Responses;
using Ordering.Domain.OrderAggregate;

namespace Ordering.Application.Mappers;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, OrderResponse>().ReverseMap();
        CreateMap<Order, CreateOrderCommand>().ReverseMap();
        CreateMap<Order, UpdateOrderCommand>().ReverseMap();
        //CreateMap<CreateOrderCommand, BasketCheckoutEvent>().ReverseMap();
        //CreateMap<CreateOrderCommand, BasketCheckoutEventV2>().ReverseMap();
    }
}