using Microsoft.EntityFrameworkCore;
using RHWalks.API.Data;
using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public class SQLProductRepository : IProductRepository
    {
        private readonly RHWalksDbContext dbContext;

        public SQLProductRepository(RHWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Product>> GetAllAsync(string? filterOn = null, string? filterQuery = null)
        {
            var products = dbContext.Products
                .Include(p => p.Cooperative)
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filterOn) && !string.IsNullOrWhiteSpace(filterQuery))
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    products = products.Where(p => p.Name.Contains(filterQuery));
                }
                else if (filterOn.Equals("Category", StringComparison.OrdinalIgnoreCase))
                {
                    products = products.Where(p => p.Category.Name.Contains(filterQuery));
                }
            }

            return await products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await dbContext.Products
                .Include(p => p.Cooperative)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            await dbContext.Products.AddAsync(product);
            await dbContext.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> UpdateAsync(Guid id, Product product)
        {
            var existing = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (existing == null) return null;

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.IndicativePrice = product.IndicativePrice;
            existing.Unit = product.Unit;
            existing.ImageUrl = product.ImageUrl;
            existing.IsAvailable = product.IsAvailable;
            existing.CooperativeId = product.CooperativeId;
            existing.CategoryId = product.CategoryId;

            await dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<Product?> DeleteAsync(Guid id)
        {
            var existing = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (existing == null) return null;

            dbContext.Products.Remove(existing);
            await dbContext.SaveChangesAsync();
            return existing;
        }
    }
}