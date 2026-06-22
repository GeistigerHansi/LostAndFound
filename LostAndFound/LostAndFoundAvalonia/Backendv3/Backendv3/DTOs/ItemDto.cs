using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Server.DTOs
{
    /// <summary>
    /// DTO für Item – wird nach außen gegeben (kein Claims-NavigationProperty).
    /// </summary>
    public class ItemDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Titel ist erforderlich.")]
        [StringLength(100, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fundort ist erforderlich.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        public DateTime FoundDate { get; set; }

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Unclaimed";

        public List<TagDto> Tags { get; set; } = new();
    }

    /// <summary>
    /// DTO für das Anlegen / Bearbeiten eines Items (ohne Id, die wird vom Server vergeben).
    /// </summary>
    public class CreateItemDto
    {
        [Required(ErrorMessage = "Titel ist erforderlich.")]
        [StringLength(100, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fundort ist erforderlich.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        public DateTime FoundDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [StringLength(20)]
        public string Status { get; set; } = "Unclaimed";
    }
}
