namespace RHWalks.API.Models.Domain
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal IndicativePrice { get; set; }
        public string Unit { get; set; }           
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }

        // Relations
        public Guid CooperativeId { get; set; }
        public Cooperative Cooperative { get; set; }

        public Guid CategoryId { get; set; }
        public ProductCategory Category { get; set; }
    }
}