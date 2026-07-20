using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RHWalks.API.CustomActionFilters;
using RHWalks.API.Models.Domain;
using RHWalks.API.Models.DTO;
using RHWalks.API.Repositories;
using System.Security.Claims;

namespace RHWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IReviewRepository reviewRepository;

        public ReviewsController(IMapper mapper, IReviewRepository reviewRepository)
        {
            this.mapper = mapper;
            this.reviewRepository = reviewRepository;
        }

        // GET public : voir les avis d'une coopérative ou d'un produit
        // ex: /api/reviews?targetType=Cooperative&targetId=...
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? targetType, [FromQuery] Guid? targetId)
        {
            var reviews = await reviewRepository.GetAllAsync(targetType, targetId);
            return Ok(mapper.Map<List<ReviewDto>>(reviews));
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var review = await reviewRepository.GetByIdAsync(id);
            if (review == null) return NotFound();
            return Ok(mapper.Map<ReviewDto>(review));
        }

        // GET public : note moyenne d'une cible
        // ex: /api/reviews/average?targetType=Cooperative&targetId=...
        [HttpGet]
        [Route("average")]
        public async Task<IActionResult> GetAverage([FromQuery] string targetType, [FromQuery] Guid targetId)
        {
            var (average, count) = await reviewRepository.GetAverageRatingAsync(targetType, targetId);
            return Ok(new { targetType, targetId, average, count });
        }

        // Créer un avis : tout utilisateur connecté (Buyer, Cooperative, Admin)
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Buyer,Cooperative,Admin")]
        public async Task<IActionResult> Create([FromBody] AddReviewRequestDto addDto)
        {
            var review = mapper.Map<Review>(addDto);

            // On récupère l'id de l'utilisateur connecté depuis son token
            review.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";

            review = await reviewRepository.CreateAsync(review);
            var dto = mapper.Map<ReviewDto>(review);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        // Supprimer un avis : Admin seulement (modération)
        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var review = await reviewRepository.DeleteAsync(id);
            if (review == null) return NotFound();
            return Ok(mapper.Map<ReviewDto>(review));
        }
    }
}