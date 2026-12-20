// Dosya: Models/ViewModels/Admin/AnswerAdminViewModel.cs
namespace QAPortal.Models.ViewModels.Admin
{
    public class AnswerListItemViewModel
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public int QuestionId { get; set; }
        public string QuestionTitle { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public int VoteScore { get; set; }
        public bool IsAccepted { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
