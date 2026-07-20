using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RHWalks.API.CustomActionFilters;
using RHWalks.API.Models.Domain;
using RHWalks.API.Models.DTO;
using RHWalks.API.Repositories;

namespace RHWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CooperativesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly ICooperativeRepository cooperativeRepository;

        public CooperativesController(IMapper mapper, ICooperativeRepository cooperativeRepository)
        {
            this.mapper = mapper;
            this.cooperativeRepository = cooperativeRepository;
        }

        // GET: /api/cooperatives?filterOn=City&filterQuery=Agadir
        // PUBLIC : les visiteurs peuvent consulter sans compte
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery)
        {
            var cooperatives = await cooperativeRepository.GetAllAsync(filterOn, filterQuery);
            return Ok(mapper.Map<List<CooperativeDto>>(cooperatives));
        }

        // GET: /api/cooperatives/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var cooperative = await cooperativeRepository.GetByIdAsync(id);
            if (cooperative == null) return NotFound();
            return Ok(mapper.Map<CooperativeDto>(cooperative));
        }

        // POST: /api/cooperatives
        // Réservé aux comptes Cooperative et Admin
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Cooperative,Admin")]
        public async Task<IActionResult> Create([FromBody] AddCooperativeRequestDto addDto)
        {
            var cooperative = mapper.Map<Cooperative>(addDto);
            cooperative.IsValidated = false; // toujours en attente de validation admin
            cooperative = await cooperativeRepository.CreateAsync(cooperative);

            var dto = mapper.Map<CooperativeDto>(cooperative);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        // PUT: /api/cooperatives/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        [Authorize(Roles = "Cooperative,Admin")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateCooperativeRequestDto updateDto)
        {
            var cooperative = mapper.Map<Cooperative>(updateDto);
            cooperative = await cooperativeRepository.UpdateAsync(id, cooperative);
            if (cooperative == null) return NotFound();
            return Ok(mapper.Map<CooperativeDto>(cooperative));
        }

        // DELETE: /api/cooperatives/{id}
        // Seul l'Admin peut supprimer
        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var cooperative = await cooperativeRepository.DeleteAsync(id);
            if (cooperative == null) return NotFound();
            return Ok(mapper.Map<CooperativeDto>(cooperative));
        }
        // PATCH /api/cooperatives/{id}/validate?value=true
        [HttpPatch]
        [Route("{id:Guid}/validate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetValidation([FromRoute] Guid id, [FromQuery] bool value = true)
        {
            var cooperative = await cooperativeRepository.SetValidationAsync(id, value);
            if (cooperative == null) return NotFound();
            return Ok(mapper.Map<CooperativeDto>(cooperative));
        }
    }
}