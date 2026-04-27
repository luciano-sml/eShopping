using Basket.Application.Mappers;
using Basket.Application.Queries;
using Basket.Application.Responses;
using Basket.Domain.Repositories;
using MediatR;

namespace Basket.Application.Handlers.QueriesHandlers;

public class GetBasketByUserHandler : IRequestHandler<GetBasketByUserQuery, ShoppingCartResponse>
{
    private readonly IBasketRepository _basketRepository;

    public GetBasketByUserHandler(IBasketRepository basketRepository)
    {
        _basketRepository = basketRepository;
    }
    public async Task<ShoppingCartResponse> Handle(GetBasketByUserQuery request, CancellationToken cancellationToken)
    {
        var shoppingCart = await _basketRepository.GetBasketAsync(request.UserId);
        var shoppingCartResponse = BasketMapper.Mapper.Map<ShoppingCartResponse>(shoppingCart);
        return shoppingCartResponse;
    }
}