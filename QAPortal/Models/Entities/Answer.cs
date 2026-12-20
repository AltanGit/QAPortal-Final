// Dosya: Models/Entities/Answer.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.Entities
{
    public class Answer : BaseEntity
    {
        [Required]
        public string Content { get; set; } = string.Empty;

        public bool IsAccepted { get; set; } = false;

        // Foreign Keys
        public int QuestionId { get; set; }
        public Question Question { get; set; } = null!;

        public int UserId { get; set; }
        public AppUser User { get; set; } = null!;

        // Navigation Properties
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
