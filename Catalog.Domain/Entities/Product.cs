using Catalog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

namespace Catalog.Domain.Entities
{
    public class Product :BaseEntity
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int quantidademaxima {get; set;}
        public string? CategoryId { get; set; }
        public required Category Category { get; set; }
        public string? BrandId  { get; set; }
        public required Brand Brand { get; set; }

    }
}
