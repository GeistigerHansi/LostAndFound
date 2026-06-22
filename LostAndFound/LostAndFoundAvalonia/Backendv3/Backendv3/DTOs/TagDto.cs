using System.ComponentModel.DataAnnotations;

namespace Server.DTOs
{
    public class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateTagDto
    {
        [Required(ErrorMessage = "Tag-Name ist erforderlich.")]
        [StringLength(50, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
    }
}
