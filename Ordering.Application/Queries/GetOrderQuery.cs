using MediatR;
using Ordering.Application.Responses;

namespace Ordering.Application.Queries;

public class GetOrderQuery : IRequest<List<OrderResponse>>
{
    public int BuyerId { get; set; }

    public GetOrderQuery(int buyerId)
    {
        BuyerId = buyerId;
    }
}