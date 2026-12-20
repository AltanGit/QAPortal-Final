// Dosya: Models/Entities/Report.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.Entities
{
    public class Report : BaseEntity
    {
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Pending"; // "Pending", "Reviewed", "Dismissed"

        [MaxLength(500)]
        public string? AdminNote { get; set; }

        // Foreign Keys
        public int ReporterUserId { get; set; }
        public AppUser ReporterUser { get; set; } = null!;

        public int? QuestionId { get; set; }
        public Question? Question { get; set; }

        public int? AnswerId { get; set; }
        public Answer? Answer { get; set; }
    }
}
