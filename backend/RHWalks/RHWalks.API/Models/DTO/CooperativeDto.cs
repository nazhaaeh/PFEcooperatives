namespace RHWalks.API.Models.DTO
{
    public class CooperativeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Story { get; set; }
        public int FoundedYear { get; set; }
        public int MembersCount { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool AcceptsVisits { get; set; }
        public bool IsValidated { get; set; }
        public string? ImageUrl { get; set; }
        public RegionDto Region { get; set; }
    }
}