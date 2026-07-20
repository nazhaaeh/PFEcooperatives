using System.ComponentModel.DataAnnotations;

namespace RHWalks.API.Models.DTO
{
    public class UpdateProductRequestDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Range(0, 1000000)]
        public decimal IndicativePrice { get; set; }

        [Required]
        public string Unit { get; set; }

        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }

        [Required]
        public Guid CooperativeId { get; set; }

        [Required]
        public Guid CategoryId { get; set; }
    }
}