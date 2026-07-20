namespace RHWalks.API.Models.DTO
{
    public class ContactRequestDto
    {
        public Guid Id { get; set; }
        public string Type { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
        public string SenderUserId { get; set; }
        public CooperativeDto Cooperative { get; set; }
    }
}