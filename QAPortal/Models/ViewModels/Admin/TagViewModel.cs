// Dosya: Models/ViewModels/Admin/TagViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.ViewModels.Admin
{
    public class TagListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int UsageCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TagFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Etiket adı zorunludur.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Etiket adı 2 ile 60 karakter arasında olmalıdır.")]
        [Display(Name = "Etiket Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
