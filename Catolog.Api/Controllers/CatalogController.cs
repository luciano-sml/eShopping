using Catalog.Domain.Entities;
using Catalog.Infrastructure.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catolog.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CatalogController : ControllerBase
    {
        private readonly CatalogContext _context;

        public CatalogController(CatalogContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            // Retrieve all products, including category and brand info
            var products = await _context.Products
                                         .Include(p => p.Category)
                                         .Include(p => p.Brand)
                                         .ToListAsync();
            return Ok(products);
        }

       /* [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(
    int? categoryId,
    int? brandId)
        {
            IQueryable<Product> query = _context.Products
                                                .Include(p => p.Category)
                                                .Include(p => p.Brand);
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }
            if (brandId.HasValue)
            {
                query = query.Where(p => p.BrandId == brandId.Value);
            }

            var products = await query.ToListAsync();
            return Ok(products);
        }
*/

       /* [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(
    string? search, int? categoryId, int? brandId, string? sort,
    int page = 1, int pageSize = 20)
        {
            // ... build 'query' as IQueryable with filters ...
            // ... count, apply sorting and pagination ...
            // ... execute and return results ...
        }*/


       /* [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _context.Products
                                        .Include(p => p.Category)
                                        .Include(p => p.Brand)
                                        .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound(); // returns 404 if no product with that ID
            }
            return Ok(product);
        }*/

       /* [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product newProduct)
        {
            // Validate CategoryId and BrandId (optional)
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductById), new { id = newProduct.Id }, newProduct);
        }*/



       /* [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product updatedProduct)
        {
            if (id != updatedProduct.Id)
            {
                return BadRequest("Product ID mismatch");
            }

            bool exists = await _context.Products.AnyAsync(p => p.Id == id);
            if (!exists)
            {
                return NotFound();
            }

            _context.Entry(updatedProduct).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return NoContent();
        }
*/

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
