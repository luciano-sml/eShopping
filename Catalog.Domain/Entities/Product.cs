using Catalog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

namespace Catalog.Domain.Entities
{
    internal class Product :BaseEntity
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int quantidademaxima {get; set;}
        public int CategoryId { get; set; }
        public required Category Category { get; set; }
        public int BrandId  { get; set; }
        public required Brand Brand { get; set; }

    }
}
