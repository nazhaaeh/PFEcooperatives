namespace RHWalks.API.Models.DTO
{
    public class ReviewDto
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsReported { get; set; }
        public string TargetType { get; set; }
        public Guid TargetId { get; set; }
        public string UserId { get; set; }
    }
}