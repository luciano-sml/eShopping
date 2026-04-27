using AutoMapper;
using MediatR;
using Ordering.Application.Queries;
using Ordering.Application.Responses;
using Ordering.Domain.Repositories;

namespace Ordering.Application.Handlers.QueriesHandlers;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, List<OrderResponse>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public GetOrderQueryHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }
    public async Task<List<OrderResponse>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var orderList = await _orderRepository.GetByIdAsync(request.BuyerId);
        return _mapper.Map<List<OrderResponse>>(orderList);
    }
}