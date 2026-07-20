using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RHWalks.API.Data;
using RHWalks.API.Models.DTO;

namespace RHWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly RHWalksDbContext dbContext;

        public DashboardController(RHWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // GET /api/dashboard/stats
        [HttpGet]
        [Route("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = new DashboardStatsDto
            {
                TotalCooperatives = await dbContext.Cooperatives.CountAsync(),
                ValidatedCooperatives = await dbContext.Cooperatives.CountAsync(c => c.IsValidated),
                PendingCooperatives = await dbContext.Cooperatives.CountAsync(c => !c.IsValidated),
                TotalProducts = await dbContext.Products.CountAsync(),
                TotalReviews = await dbContext.Reviews.CountAsync(),
                TotalContactRequests = await dbContext.ContactRequests.CountAsync(),
                NewContactRequests = await dbContext.ContactRequests.CountAsync(r => r.Status == "Nouvelle")
            };

            // Coopératives par région
            stats.CooperativesByRegion = await dbContext.Cooperatives
                .Include(c => c.Region)
                .GroupBy(c => c.Region.Name)
                .Select(g => new RegionStatDto { RegionName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            // Produits par catégorie
            stats.ProductsByCategory = await dbContext.Products
                .Include(p => p.Category)
                .GroupBy(p => p.Category.Name)
                .Select(g => new CategoryStatDto { CategoryName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            return Ok(stats);
        }
    }
}