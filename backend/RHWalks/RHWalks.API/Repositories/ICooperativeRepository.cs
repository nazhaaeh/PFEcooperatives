using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public interface ICooperativeRepository
    {
        Task<List<Cooperative>> GetAllAsync(string? filterOn = null, string? filterQuery = null);
        Task<Cooperative?> GetByIdAsync(Guid id);
        Task<Cooperative> CreateAsync(Cooperative cooperative);
        Task<Cooperative?> UpdateAsync(Guid id, Cooperative cooperative);
        Task<Cooperative?> DeleteAsync(Guid id);
        Task<Cooperative?> SetValidationAsync(Guid id, bool isValidated);
    }
}