using System;
using System.ComponentModel.DataAnnotations;

namespace LostAndFound.WPF.Model
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Name des Antragstellers ist erforderlich.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name muss zwischen 2 und 100 Zeichen lang sein.")]
        public string ClaimantName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kontakt ist erforderlich.")]
        [StringLength(200, ErrorMessage = "Kontakt darf maximal 200 Zeichen lang sein.")]
        public string ClaimantContact { get; set; } = string.Empty;

        public DateTime ClaimDate { get; set; } = DateTime.Now;

        [StringLength(500, ErrorMessage = "Beschreibung darf maximal 500 Zeichen lang sein.")]
        public string Description { get; set; } = string.Empty;

        public bool IsApproved { get; set; } = false;
    }
}
