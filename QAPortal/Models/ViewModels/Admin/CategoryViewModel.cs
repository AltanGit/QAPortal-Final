// Dosya: Models/ViewModels/Admin/CategoryViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.ViewModels.Admin
{
    public class CategoryListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string IconClass { get; set; } = "bi bi-folder2-open";
        public bool IsActive { get; set; }
        public int QuestionCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Kategori adı 2 ile 100 karakter arasında olmalıdır.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(400, ErrorMessage = "Açıklama en fazla 400 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [StringLength(80)]
        [Display(Name = "Bootstrap İkon Sınıfı")]
        public string IconClass { get; set; } = "bi bi-folder2-open";

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
