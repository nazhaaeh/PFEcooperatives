using System.ComponentModel.DataAnnotations;

namespace RHWalks.API.Models.DTO
{
    public class AddContactRequestDto
    {
        [Required]
        [RegularExpression("Achat|Visite|Partenariat|Export",
            ErrorMessage = "Le type doit être : Achat, Visite, Partenariat ou Export.")]
        public string Type { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; }

        [Required]
        public Guid CooperativeId { get; set; }
    }
}