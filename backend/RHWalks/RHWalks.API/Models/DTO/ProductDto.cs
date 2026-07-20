namespace RHWalks.API.Models.DTO
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal IndicativePrice { get; set; }
        public string Unit { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public CooperativeDto Cooperative { get; set; }
        public ProductCategoryDto Category { get; set; }
    }
}