using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LostAndFound.WPF.Model
{
    public class Item
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Titel ist erforderlich.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Titel muss zwischen 2 und 100 Zeichen lang sein.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Beschreibung darf maximal 500 Zeichen lang sein.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fundort ist erforderlich.")]
        [StringLength(200, ErrorMessage = "Fundort darf maximal 200 Zeichen lang sein.")]
        public string Location { get; set; } = string.Empty;

        public DateTime FoundDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Unclaimed";

        public List<Claim> Claims { get; set; } = new();

        // n:m Navigation property
        public List<Tag> Tags { get; set; } = new();
    }
}
