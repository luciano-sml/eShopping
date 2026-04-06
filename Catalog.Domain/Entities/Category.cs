namespace Catalog.Domain.Entities
{
    internal class Category: BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Product> Products { get; set; } = [];
    }
}
