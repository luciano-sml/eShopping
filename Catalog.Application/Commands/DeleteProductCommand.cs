using MediatR;

namespace Catalog.Application.Queries;

public class DeleteProductCommand : IRequest<bool>
{
    public string Id { get; set; }

    public DeleteProductCommand(string id)
    {
        Id = id;
    }
}