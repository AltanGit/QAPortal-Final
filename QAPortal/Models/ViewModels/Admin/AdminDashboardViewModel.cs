// Dosya: Models/ViewModels/Admin/AdminDashboardViewModel.cs
namespace QAPortal.Models.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public int TotalQuestions { get; set; }
        public int PendingQuestions { get; set; }
        public int TotalAnswers { get; set; }
        public int TotalUsers { get; set; }
        public int TotalCategories { get; set; }
        public int TotalTags { get; set; }
        public int PendingReports { get; set; }

        public List<RecentQuestionItemViewModel> RecentQuestions { get; set; } = new();
    }

    public class RecentQuestionItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public int AnswerCount { get; set; }
        public int ViewCount { get; set; }
        public bool IsApproved { get; set; }
        public bool IsSolved { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
