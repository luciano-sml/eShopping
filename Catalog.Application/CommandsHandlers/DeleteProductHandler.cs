using MediatR;

namespace Catalog.Application.CommandsHandlers;

public class DeleteProductHandler : IRequest<bool>
{
    public string Id { get; set; }

    public DeleteProductHandler(string id)
    {
        Id = id;
    }
}