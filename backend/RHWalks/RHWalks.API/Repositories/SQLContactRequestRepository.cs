using Microsoft.EntityFrameworkCore;
using RHWalks.API.Data;
using RHWalks.API.Models.Domain;

namespace RHWalks.API.Repositories
{
    public class SQLContactRequestRepository : IContactRequestRepository
    {
        private readonly RHWalksDbContext dbContext;

        public SQLContactRequestRepository(RHWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<ContactRequest>> GetAllAsync(Guid? cooperativeId = null, string? senderUserId = null)
        {
            var requests = dbContext.ContactRequests
                .Include(c => c.Cooperative)
                .AsQueryable();

            // Filtrer par coopérative (boîte de réception de la coop)
            if (cooperativeId.HasValue)
            {
                requests = requests.Where(c => c.CooperativeId == cooperativeId.Value);
            }

            // Filtrer par expéditeur (historique de l'acheteur)
            if (!string.IsNullOrWhiteSpace(senderUserId))
            {
                requests = requests.Where(c => c.SenderUserId == senderUserId);
            }

            return await requests.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<ContactRequest?> GetByIdAsync(Guid id)
        {
            return await dbContext.ContactRequests
                .Include(c => c.Cooperative)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<ContactRequest> CreateAsync(ContactRequest request)
        {
            request.CreatedAt = DateTime.UtcNow;
            request.Status = "Nouvelle";   // statut initial automatique
            await dbContext.ContactRequests.AddAsync(request);
            await dbContext.SaveChangesAsync();
            return request;
        }

        public async Task<ContactRequest?> UpdateStatusAsync(Guid id, string status)
        {
            var existing = await dbContext.ContactRequests.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return null;

            existing.Status = status;
            await dbContext.SaveChangesAsync();
            return existing;
        }
    }
}