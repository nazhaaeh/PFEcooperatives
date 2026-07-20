using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public interface IProductCategoryRepository
    {
        Task<List<ProductCategory>> GetAllAsync();
        Task<ProductCategory?> GetByIdAsync(Guid id);
        Task<ProductCategory> CreateAsync(ProductCategory category);
        Task<ProductCategory?> DeleteAsync(Guid id);
    }
}