// Dosya: Models/Entities/Category.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.Entities
{
    public class Category : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(120)]
        public string Slug { get; set; } = string.Empty;

        [MaxLength(400)]
        public string? Description { get; set; }

        [MaxLength(80)]
        public string IconClass { get; set; } = "bi bi-folder2-open";

        // Navigation Properties
        public ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
