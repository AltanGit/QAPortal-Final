// Dosya: Models/Entities/Question.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.Entities
{
    public class Question : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(240)]
        public string Slug { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public int ViewCount { get; set; } = 0;

        public bool IsSolved { get; set; } = false;

        public bool IsApproved { get; set; } = false;

        // Foreign Keys
        public int UserId { get; set; }
        public AppUser User { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // Navigation Properties
        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
        public ICollection<QuestionTag> QuestionTags { get; set; } = new List<QuestionTag>();
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
