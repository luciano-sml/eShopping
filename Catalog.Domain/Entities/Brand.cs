namespace Catalog.Domain.Entities
{
    public class Brand: BaseEntity
    {
        public required string Name { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();

    }
}
