using Microsoft.EntityFrameworkCore;
using RHWalks.API.Data;
using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public class SQLReviewRepository : IReviewRepository
    {
        private readonly RHWalksDbContext dbContext;

        public SQLReviewRepository(RHWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Review>> GetAllAsync(string? targetType = null, Guid? targetId = null)
        {
            var reviews = dbContext.Reviews.AsQueryable();

            // Filtrer les avis d'une coopérative ou d'un produit précis
            if (!string.IsNullOrWhiteSpace(targetType))
            {
                reviews = reviews.Where(r => r.TargetType == targetType);
            }
            if (targetId.HasValue)
            {
                reviews = reviews.Where(r => r.TargetId == targetId.Value);
            }

            return await reviews.OrderByDescending(r => r.CreatedAt).ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(Guid id)
        {
            return await dbContext.Reviews.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Review> CreateAsync(Review review)
        {
            review.CreatedAt = DateTime.UtcNow;
            await dbContext.Reviews.AddAsync(review);
            await dbContext.SaveChangesAsync();
            return review;
        }

        public async Task<Review?> DeleteAsync(Guid id)
        {
            var existing = await dbContext.Reviews.FirstOrDefaultAsync(r => r.Id == id);
            if (existing == null) return null;

            dbContext.Reviews.Remove(existing);
            await dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<(double average, int count)> GetAverageRatingAsync(string targetType, Guid targetId)
        {
            var query = dbContext.Reviews
                .Where(r => r.TargetType == targetType && r.TargetId == targetId);

            var count = await query.CountAsync();
            if (count == 0) return (0, 0);

            var average = await query.AverageAsync(r => r.Rating);
            return (Math.Round(average, 1), count);
        }
    }
}