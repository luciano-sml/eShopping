using AutoMapper;
using Basket.Application.Responses;
using Basket.Domain.Entities;
//using EventBus.Messages.Events;

namespace Basket.Application.Mappers;

public class BasketMappingProfile : Profile
{
    public BasketMappingProfile()
    {
        CreateMap<Cart, ShoppingCartResponse>().ReverseMap();
        CreateMap<CartItem, ShoppingCartItemResponse>().ReverseMap();
        //CreateMap<BasketCheckout, BasketCheckoutEvent>().ReverseMap();
        //CreateMap<BasketCheckoutV2, BasketCheckoutEventV2>().ReverseMap();
    }
}