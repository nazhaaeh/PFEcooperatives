namespace RHWalks.API.Models.Domain
{
    public class ContactRequest
    {
        public Guid Id { get; set; }
        public string Type { get; set; }             
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }         

        // Qui envoie
        public string SenderUserId { get; set; }

        // À quelle coopérative
        public Guid CooperativeId { get; set; }
        public Cooperative Cooperative { get; set; }
    }
}