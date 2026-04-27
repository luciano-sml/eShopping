using Basket.Application.Commands;
using Basket.Domain.Repositories;
using MediatR;

namespace Basket.Application.Handlers.CommandsHandlers;

public class DeleteBasketByUserHandler: IRequestHandler<DeleteBasketByUserCommand>
{
    private readonly IBasketRepository _basketRepository;

    public DeleteBasketByUserHandler(IBasketRepository basketRepository)
    {
        _basketRepository = basketRepository;
    }
    public async Task Handle(DeleteBasketByUserCommand request, CancellationToken cancellationToken)
    {
        await _basketRepository.DeleteBasketAsync(request.UserId);
        //return Unit.Value;
    }
}