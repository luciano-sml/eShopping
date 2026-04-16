using Catalog.Domain.Entities;
using Catalog.Domain.Repositories;
using Catalog.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Catalog.Infrastructure.Repositories.BrandRepository;

namespace Catalog.Infrastructure.Repositories
{
   
        public class BrandRepository : IBrandRepository
    {
            private CatalogContext _brandContext;
            public BrandRepository(CatalogContext context)
            {
            _brandContext = context;
            }

            public async Task<Brand> CreateAsync(Brand brand)
            {
            _brandContext.Add(brand);
                await _brandContext.SaveChangesAsync();
                return brand;
            }

            public async Task<Brand> GetByIdAsync(int? id)
            {
                return await _brandContext.Brands.FindAsync(id);
            }

            public async Task<IEnumerable<Brand>> GetAllBrands()
            {
                try
                {
                    var brands = await _brandContext.Brands.ToListAsync();
                    return brands;
                }
                catch (Exception)
                {
                    throw;
                }

            }

            public async Task<Brand> RemoveAsync(Brand brand)
            {
            _brandContext.Remove(brand);
                await _brandContext.SaveChangesAsync();
                return brand;
            }

            public async Task<Brand> UpdateAsync(Brand brand)
            {
            _brandContext.Update(brand);
                await _brandContext.SaveChangesAsync();
                return brand;
            }


        }
    }
