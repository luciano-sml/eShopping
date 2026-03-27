using Catalog.Domain.Catalog.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Domain
{
    internal class Brand: BaseEntity
    {
        public required string Name { get; set; }
        public ICollection<Product> Products { get; set; } = [];

    }
}
