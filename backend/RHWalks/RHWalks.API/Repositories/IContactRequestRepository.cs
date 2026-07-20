using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public interface IContactRequestRepository
    {
        Task<List<ContactRequest>> GetAllAsync(Guid? cooperativeId = null, string? senderUserId = null);
        Task<ContactRequest?> GetByIdAsync(Guid id);
        Task<ContactRequest> CreateAsync(ContactRequest request);
        Task<ContactRequest?> UpdateStatusAsync(Guid id, string status);
    }
}