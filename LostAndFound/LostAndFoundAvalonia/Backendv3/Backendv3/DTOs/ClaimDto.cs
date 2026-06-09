using System;
using System.ComponentModel.DataAnnotations;

namespace Server.DTOs
{
    /// <summary>
    /// DTO für Claim – wird nach außen gegeben.
    /// </summary>
    public class ClaimDto
    {
        public int Id { get; set; }
        public int ItemId { get; set; }

        [StringLength(100)]
        public string ClaimantName { get; set; } = string.Empty;

        [StringLength(200)]
        public string ClaimantContact { get; set; } = string.Empty;

        public DateTime ClaimDate { get; set; }

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsApproved { get; set; }
    }

    /// <summary>
    /// DTO für das Anlegen / Bearbeiten eines Claims.
    /// </summary>
    public class CreateClaimDto
    {
        [Required]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Name des Antragstellers ist erforderlich.")]
        [StringLength(100, MinimumLength = 2)]
        public string ClaimantName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kontakt ist erforderlich.")]
        [StringLength(200)]
        public string ClaimantContact { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsApproved { get; set; } = false;
    }
}
