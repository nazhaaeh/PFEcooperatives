using Microsoft.EntityFrameworkCore;
using RHWalks.API.Data;
using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public class SQLProductCategoryRepository : IProductCategoryRepository
    {
        private readonly RHWalksDbContext dbContext;

        public SQLProductCategoryRepository(RHWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<ProductCategory>> GetAllAsync()
        {
            return await dbContext.ProductCategories.ToListAsync();
        }

        public async Task<ProductCategory?> GetByIdAsync(Guid id)
        {
            return await dbContext.ProductCategories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<ProductCategory> CreateAsync(ProductCategory category)
        {
            await dbContext.ProductCategories.AddAsync(category);
            await dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<ProductCategory?> DeleteAsync(Guid id)
        {
            var existing = await dbContext.ProductCategories.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return null;

            dbContext.ProductCategories.Remove(existing);
            await dbContext.SaveChangesAsync();
            return existing;
        }
    }
}