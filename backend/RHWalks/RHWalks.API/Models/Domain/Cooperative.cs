namespace RHWalks.API.Models.Domain
{
    public class Cooperative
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

        // Relation avec Region
        public Guid RegionId { get; set; }
        public Region Region { get; set; }

        // Compte utilisateur qui gère cette coopérative
        public string? OwnerUserId { get; set; }
    }
}