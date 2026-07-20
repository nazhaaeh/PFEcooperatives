using System.ComponentModel.DataAnnotations;

namespace RHWalks.API.Models.DTO
{
    public class AddProductCategoryRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public string? Icon { get; set; }
    }
}