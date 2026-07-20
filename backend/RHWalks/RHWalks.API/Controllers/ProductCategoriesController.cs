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
    public class ProductCategoriesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IProductCategoryRepository categoryRepository;

        public ProductCategoriesController(IMapper mapper, IProductCategoryRepository categoryRepository)
        {
            this.mapper = mapper;
            this.categoryRepository = categoryRepository;
        }

        // GET public : tout le monde peut voir les catégories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await categoryRepository.GetAllAsync();
            return Ok(mapper.Map<List<ProductCategoryDto>>(categories));
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var category = await categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(mapper.Map<ProductCategoryDto>(category));
        }

        // Création réservée à l'Admin
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] AddProductCategoryRequestDto addDto)
        {
            var category = mapper.Map<ProductCategory>(addDto);
            category = await categoryRepository.CreateAsync(category);
            var dto = mapper.Map<ProductCategoryDto>(category);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var category = await categoryRepository.DeleteAsync(id);
            if (category == null) return NotFound();
            return Ok(mapper.Map<ProductCategoryDto>(category));
        }
    }
}