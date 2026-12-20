// Dosya: Models/ViewModels/Admin/QuestionAdminViewModel.cs
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QAPortal.Models.ViewModels.Admin
{
    public class QuestionListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public int AnswerCount { get; set; }
        public int ViewCount { get; set; }
        public int VoteScore { get; set; }
        public bool IsSolved { get; set; }
        public bool IsApproved { get; set; }
        public bool IsActive { get; set; }
        public List<string> Tags { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class QuestionEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Soru başlığı zorunludur.")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Soru başlığı 10 ile 200 karakter arasında olmalıdır.")]
        [Display(Name = "Soru Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soru içeriği zorunludur.")]
        [MinLength(20, ErrorMessage = "Soru içeriği en az 20 karakter olmalıdır.")]
        [Display(Name = "Soru İçeriği")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Etiketler")]
        public List<int> SelectedTagIds { get; set; } = new();

        [Display(Name = "Onaylandı")]
        public bool IsApproved { get; set; }

        [Display(Name = "Çözüldü")]
        public bool IsSolved { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public List<SelectListItem> Categories { get; set; } = new();
        public List<SelectListItem> AvailableTags { get; set; } = new();
    }
}
