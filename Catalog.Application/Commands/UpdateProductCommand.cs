using Catalog.Domain.Entities;
using MediatR;


namespace Catalog.Application.Commands;

public class UpdateProductCommand : IRequest<Product>
{
    
    public string Id { get; set; }
    
    public string Name { get; set; }
    public string Summary { get; set; }
    public string Description { get; set; }
    public string ImageFile { get; set; }
    public decimal Price { get; set; }
    public Brand Brands { get; set; }
    public Category Categories { get; set; }
}