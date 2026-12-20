using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace QAPortal.Models.Entities;

public class AppUser : IdentityUser<int>
{
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, MaxLength(30)] public string Role { get; set; } = "User";
    [MaxLength(300)] public string? AvatarUrl { get; set; }
    [MaxLength(500)] public string? Bio { get; set; }
    public int ReputationScore { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
