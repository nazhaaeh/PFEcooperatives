using System.ComponentModel.DataAnnotations;

namespace RHWalks.API.Models.DTO
{
    public class UpdateContactStatusDto
    {
        [Required]
        [RegularExpression("Nouvelle|Lue|Traitée",
            ErrorMessage = "Le statut doit être : Nouvelle, Lue ou Traitée.")]
        public string Status { get; set; }
    }
}