namespace RHWalks.API.Models.Domain
{
    public class Review
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }              // note de 1 à 5
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsReported { get; set; }         // signalé comme inapproprié ?

        public string TargetType { get; set; }       // "Cooperative" ou "Product"
        public Guid TargetId { get; set; }           // l'id de la coop ou du produit visé

        public string UserId { get; set; }           // qui a écrit l'avis
    }
}