// Dosya: Models/Entities/Vote.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.Entities
{
    public class Vote : BaseEntity
    {
        [Range(-1, 1)]
        public int Value { get; set; } // +1 (Upvote) veya -1 (Downvote)

        // Foreign Keys
        public int UserId { get; set; }
        public AppUser User { get; set; } = null!;

        public int? QuestionId { get; set; }
        public Question? Question { get; set; }

        public int? AnswerId { get; set; }
        public Answer? Answer { get; set; }
    }
}
