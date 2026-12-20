using System.ComponentModel.DataAnnotations;
using QAPortal.Models.Entities;

namespace QAPortal.Models.ViewModels;

public record Topic(int Id, string Name, string? Description, int Count);
public record QuestionRow(int Id, string Title, string Content, int Views, int Score, int Replies, bool Solved,
    bool Approved, bool Active, DateTime Date, string Author, int UserId, string Category, int CategoryId, List<Topic> Tags);
public record Feed(List<QuestionRow> Rows, int Count, List<Topic> Categories, List<Topic> Tags,
    string? Search, int? Category, int? Tag, string Sort, int Page, int Pages, int Members, int Answers);
public record MemberPage(AppUser Author, List<QuestionRow> Questions, List<Answer> Answers, bool Mine);
public record VoteBox(int QuestionId, int? AnswerId, int OwnerId, ICollection<Vote> Votes);
public record Discussion(Question Question, int ViewerId, bool Published);
public class Editor
{
    public int Id { get; set; }
    [Required, StringLength(200, MinimumLength = 10, ErrorMessage = "Başlık 10–200 karakter olmalı.")]
    public string Title { get; set; } = "";
    [Required, StringLength(12000, MinimumLength = 20, ErrorMessage = "Açıklama 20–12000 karakter olmalı.")]
    public string Content { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçmelisin.")] public int CategoryId { get; set; }
    public List<int> Tags { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Tag> Options { get; set; } = new();
}
