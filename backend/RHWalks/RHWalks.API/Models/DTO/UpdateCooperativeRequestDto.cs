using System.ComponentModel.DataAnnotations;

namespace RHWalks.API.Models.DTO
{
    public class UpdateCooperativeRequestDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Required]
        public string Story { get; set; }

        [Range(1950, 2026)]
        public int FoundedYear { get; set; }

        [Range(1, 10000)]
        public int MembersCount { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string City { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool AcceptsVisits { get; set; }
        public string? ImageUrl { get; set; }

        [Required]
        public Guid RegionId { get; set; }
    }
}
