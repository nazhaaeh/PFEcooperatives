using System.ComponentModel.DataAnnotations;

namespace RHWalks.API.Models.DTO
{
    public class AddReviewRequestDto
    {
        [Required]
        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5.")]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        [Required]
        [RegularExpression("Cooperative|Product", ErrorMessage = "TargetType doit être 'Cooperative' ou 'Product'.")]
        public string TargetType { get; set; }

        [Required]
        public Guid TargetId { get; set; }
    }
}