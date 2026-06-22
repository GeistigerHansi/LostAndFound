using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LostAndFound.WPF.Model
{
    public class Tag
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tag-Name ist erforderlich.")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Tag-Name muss zwischen 1 und 50 Zeichen lang sein.")]
        public string Name { get; set; } = string.Empty;

        // Navigation property (n:m)
        public List<Item> Items { get; set; } = new();
    }
}
