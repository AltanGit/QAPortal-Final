// Dosya: Models/Entities/Tag.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.Entities
{
    public class Tag : BaseEntity
    {
        [Required]
        [MaxLength(60)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string Slug { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }

        // Navigation Properties
        public ICollection<QuestionTag> QuestionTags { get; set; } = new List<QuestionTag>();
    }
}
