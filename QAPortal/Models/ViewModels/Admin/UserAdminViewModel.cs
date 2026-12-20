// Dosya: Models/ViewModels/Admin/UserAdminViewModel.cs
namespace QAPortal.Models.ViewModels.Admin
{
    public class UserListItemViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public int ReputationScore { get; set; }
        public int QuestionCount { get; set; }
        public int AnswerCount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
