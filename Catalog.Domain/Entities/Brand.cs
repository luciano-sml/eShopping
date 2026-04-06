namespace Catalog.Domain.Entities
{
    internal class Brand: BaseEntity
    {
        public required string Name { get; set; }
        public ICollection<Product> Products { get; set; } = [];

    }
}
