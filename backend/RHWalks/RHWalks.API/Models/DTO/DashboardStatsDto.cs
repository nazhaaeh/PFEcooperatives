namespace RHWalks.API.Models.DTO
{
    public class DashboardStatsDto
    {
        public int TotalCooperatives { get; set; }
        public int ValidatedCooperatives { get; set; }
        public int PendingCooperatives { get; set; }
        public int TotalProducts { get; set; }
        public int TotalReviews { get; set; }
        public int TotalContactRequests { get; set; }
        public int NewContactRequests { get; set; }
        public List<RegionStatDto> CooperativesByRegion { get; set; } = new();
        public List<CategoryStatDto> ProductsByCategory { get; set; } = new();
    }

    public class RegionStatDto
    {
        public string RegionName { get; set; }
        public int Count { get; set; }
    }

    public class CategoryStatDto
    {
        public string CategoryName { get; set; }
        public int Count { get; set; }
    }
}