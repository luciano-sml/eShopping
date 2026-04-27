using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Commands;

using Ordering.Domain.OrderAggregate;
using Ordering.Domain.Repositories;

namespace Ordering.Application.Handlers.CommandsHandlers;

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<DeleteOrderCommandHandler> _logger;

    public DeleteOrderCommandHandler(IOrderRepository orderRepository, ILogger<DeleteOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }
    public async Task Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var orderToDelete = await _orderRepository.GetByIdAsync(request.Id);
        if (orderToDelete == null)
        {
             throw new Exception($"Order with Id {request.Id} not found");
        }

        //await _orderRepository.(orderToDelete);
        _logger.LogInformation($"Order with Id {request.Id} is deleted successfully.");
        //return Unit.Value;
    }
}