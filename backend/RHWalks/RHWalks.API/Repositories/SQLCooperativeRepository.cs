using Microsoft.EntityFrameworkCore;
using RHWalks.API.Data;
using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public class SQLCooperativeRepository : ICooperativeRepository
    {
        private readonly RHWalksDbContext dbContext;

        public SQLCooperativeRepository(RHWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Cooperative>> GetAllAsync(string? filterOn = null, string? filterQuery = null)
        {
            var cooperatives = dbContext.Cooperatives
                .Include(c => c.Region)
                .AsQueryable();

            // Filtrage (par ville, nom, région...)
            if (!string.IsNullOrWhiteSpace(filterOn) && !string.IsNullOrWhiteSpace(filterQuery))
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    cooperatives = cooperatives.Where(c => c.Name.Contains(filterQuery));
                }
                else if (filterOn.Equals("City", StringComparison.OrdinalIgnoreCase))
                {
                    cooperatives = cooperatives.Where(c => c.City.Contains(filterQuery));
                }
            }

            return await cooperatives.ToListAsync();
        }

        public async Task<Cooperative?> GetByIdAsync(Guid id)
        {
            return await dbContext.Cooperatives
                .Include(c => c.Region)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Cooperative> CreateAsync(Cooperative cooperative)
        {
            await dbContext.Cooperatives.AddAsync(cooperative);
            await dbContext.SaveChangesAsync();
            return cooperative;
        }

        public async Task<Cooperative?> UpdateAsync(Guid id, Cooperative cooperative)
        {
            var existing = await dbContext.Cooperatives.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return null;

            existing.Name = cooperative.Name;
            existing.Story = cooperative.Story;
            existing.FoundedYear = cooperative.FoundedYear;
            existing.MembersCount = cooperative.MembersCount;
            existing.Phone = cooperative.Phone;
            existing.City = cooperative.City;
            existing.Latitude = cooperative.Latitude;
            existing.Longitude = cooperative.Longitude;
            existing.AcceptsVisits = cooperative.AcceptsVisits;
            existing.ImageUrl = cooperative.ImageUrl;
            existing.RegionId = cooperative.RegionId;

            await dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<Cooperative?> DeleteAsync(Guid id)
        {
            var existing = await dbContext.Cooperatives.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return null;

            dbContext.Cooperatives.Remove(existing);
            await dbContext.SaveChangesAsync();
            return existing;
        }
        public async Task<Cooperative?> SetValidationAsync(Guid id, bool isValidated)
        {
            var existing = await dbContext.Cooperatives.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return null;

            existing.IsValidated = isValidated;
            await dbContext.SaveChangesAsync();
            return existing;
        }
    }
}