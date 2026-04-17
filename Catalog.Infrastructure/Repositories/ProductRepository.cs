using Azure;
using Azure.Core;
using Catalog.Domain.Entities;
using Catalog.Domain.Repositories;
using Catalog.Domain.Specs;
using Catalog.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Catalog.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly CatalogContext _context;

        public ProductRepository(CatalogContext context)
        {
            _context = context;
        }

        public async Task<Product> CreateProduct(Product product)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product> GetProduct(string id)
        {
            //return await _context.Produtos.FindAsync(id);
            return await _context.Products.Include(c => c.Category)
               .SingleOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetProdutosAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> DeleteProduct(Product product)
        {
            _context.Remove(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product> UpdateProduct(Product product)
        {
            _context.Update(product);
            await _context.SaveChangesAsync();
            return product;
        }



        public async Task<Pagination<Product>> GetProducts(CatalogSpecParams catalogSpecParams)
        {
            
            var filter =string.Empty;
            var sort = string.Empty;
            if (!string.IsNullOrEmpty(catalogSpecParams.Search))
            {
                var searchFilter = catalogSpecParams.Search;
                filter = searchFilter;
            }
            if (!string.IsNullOrEmpty(catalogSpecParams.BrandId))
            {
                var brandFilter = catalogSpecParams.BrandId;
                filter = brandFilter;
            }
            if (!string.IsNullOrEmpty(catalogSpecParams.TypeId))
            {
                var typeFilter = catalogSpecParams.TypeId;
                filter = typeFilter;
            }

            if (!string.IsNullOrEmpty(catalogSpecParams.Sort))
            {
                var typeFilter = catalogSpecParams.Sort;
                sort = typeFilter;
            }

            IQueryable<Product> query = _context.Products
                                        .Include(p => p.Category)
                                        .Include(p => p.Brand);

            if (!string.IsNullOrEmpty(filter))
            {
                query = query.Where(p => p.BrandId.Contains(filter) || p.CategoryId.Contains(filter));
            }

            query = query.Skip((catalogSpecParams.PageIndex - 1) * catalogSpecParams.PageSize)
             .Take(catalogSpecParams.PageSize);

            query = sort.ToLower() switch
            {
                "name" => query.OrderBy(x => x.Name),
                "price" => query.OrderBy(x => x.Price),
                _ => query.OrderBy(x => x.Id) // Default sort
            };

            var products = await query.ToListAsync();

            var cont = products.Count();   
            return new Pagination<Product>
            {
                PageSize = catalogSpecParams.PageSize,
                PageIndex = catalogSpecParams.PageIndex,
                Data = products,
                Count = cont,
            };
        }

       /* private async Task<IReadOnlyList<Product>> DataFilter(CatalogSpecParams catalogSpecParams, Product filter)
        {
            switch (catalogSpecParams.Sort)
            {
                case "priceAsc":
                    return await _context
                        .Products
                        .Find(filter)
                        .Sort(Builders<Product>.Sort.Ascending("Price"))
                        .Skip(catalogSpecParams.PageSize * (catalogSpecParams.PageIndex - 1))
                        .Limit(catalogSpecParams.PageSize)
                        .ToListAsync();
                case "priceDesc":
                    return await _context
                        .Products
                        .Find(filter)
                        .Sort(Builders<Product>.Sort.Descending("Price"))
                        .Skip(catalogSpecParams.PageSize * (catalogSpecParams.PageIndex - 1))
                        .Limit(catalogSpecParams.PageSize)
                        .ToListAsync();
                default:
                    return await _context
                        .Products
                        .Find(filter)
                        .Sort(Builders<Product>.Sort.Ascending("Name"))
                        .Skip(catalogSpecParams.PageSize * (catalogSpecParams.PageIndex - 1))
                        .Limit(catalogSpecParams.PageSize)
                        .ToListAsync();
            }
        }
*/
        public async Task<Product> GetProductByName(string name)
        {
            var products = await _context.Products
              .SingleOrDefaultAsync(p => p.Name == name);

            return products;

        }

        public async Task<IEnumerable<Product>> GetProductByBrand(string name)
        {
            var products = await _context.Products.Include(b => b.Brand)
              .Where(p => p.Brand.Name == name)
              .ToListAsync();

            return products;

        }

    }
}
