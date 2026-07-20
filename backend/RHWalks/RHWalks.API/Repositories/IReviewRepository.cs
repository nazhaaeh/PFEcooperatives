using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetAllAsync(string? targetType = null, Guid? targetId = null);
        Task<Review?> GetByIdAsync(Guid id);
        Task<Review> CreateAsync(Review review);
        Task<Review?> DeleteAsync(Guid id);

        Task<(double average, int count)> GetAverageRatingAsync(string targetType, Guid targetId);
    }
}