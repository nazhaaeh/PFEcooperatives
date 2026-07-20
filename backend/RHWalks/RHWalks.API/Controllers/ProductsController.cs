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
    public class ProductsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IProductRepository productRepository;

        public ProductsController(IMapper mapper, IProductRepository productRepository)
        {
            this.mapper = mapper;
            this.productRepository = productRepository;
        }

        // GET public : les visiteurs consultent librement
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery)
        {
            var products = await productRepository.GetAllAsync(filterOn, filterQuery);
            return Ok(mapper.Map<List<ProductDto>>(products));
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var product = await productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(mapper.Map<ProductDto>(product));
        }

        // Création réservée aux coopératives et à l'admin
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Cooperative,Admin")]
        public async Task<IActionResult> Create([FromBody] AddProductRequestDto addDto)
        {
            var product = mapper.Map<Product>(addDto);
            product = await productRepository.CreateAsync(product);
            var dto = mapper.Map<ProductDto>(product);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        [Authorize(Roles = "Cooperative,Admin")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateProductRequestDto updateDto)
        {
            var product = mapper.Map<Product>(updateDto);
            product = await productRepository.UpdateAsync(id, product);
            if (product == null) return NotFound();
            return Ok(mapper.Map<ProductDto>(product));
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Cooperative,Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var product = await productRepository.DeleteAsync(id);
            if (product == null) return NotFound();
            return Ok(mapper.Map<ProductDto>(product));
        }
    }
}