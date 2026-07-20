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
    public class ContactRequestsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IContactRequestRepository contactRepository;

        public ContactRequestsController(IMapper mapper, IContactRequestRepository contactRepository)
        {
            this.mapper = mapper;
            this.contactRepository = contactRepository;
        }

        // Liste des demandes — filtrable par coopérative ou par expéditeur
        // Réservé aux connectés (une coop voit ses demandes, un acheteur son historique)
        [HttpGet]
        [Authorize(Roles = "Buyer,Cooperative,Admin")]
        public async Task<IActionResult> GetAll([FromQuery] Guid? cooperativeId, [FromQuery] string? senderUserId)
        {
            var requests = await contactRepository.GetAllAsync(cooperativeId, senderUserId);
            return Ok(mapper.Map<List<ContactRequestDto>>(requests));
        }

        [HttpGet]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Buyer,Cooperative,Admin")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var request = await contactRepository.GetByIdAsync(id);
            if (request == null) return NotFound();
            return Ok(mapper.Map<ContactRequestDto>(request));
        }

        // Envoyer une demande de contact : tout utilisateur connecté
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Buyer,Cooperative,Admin")]
        public async Task<IActionResult> Create([FromBody] AddContactRequestDto addDto)
        {
            var request = mapper.Map<ContactRequest>(addDto);

            // On récupère l'expéditeur depuis le token (sécurisé)
            request.SenderUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";

            request = await contactRepository.CreateAsync(request);
            var dto = mapper.Map<ContactRequestDto>(request);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        // La coopérative change le statut : Nouvelle → Lue → Traitée
        [HttpPut]
        [Route("{id:Guid}/status")]
        [ValidateModel]
        [Authorize(Roles = "Cooperative,Admin")]
        public async Task<IActionResult> UpdateStatus([FromRoute] Guid id, [FromBody] UpdateContactStatusDto statusDto)
        {
            var request = await contactRepository.UpdateStatusAsync(id, statusDto.Status);
            if (request == null) return NotFound();
            return Ok(mapper.Map<ContactRequestDto>(request));
        }
    }
}