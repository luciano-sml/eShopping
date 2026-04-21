using Basket.Application.Responses;
using MediatR;

namespace Basket.Application.Queries;

public class GetBasketByUserQuery : IRequest<ShoppingCartResponse>
{
    public string UserId { get; set; }

    public GetBasketByUserQuery(string userId)
    {
        UserId = userId;
    }
}