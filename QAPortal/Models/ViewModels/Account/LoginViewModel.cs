// Dosya: Models/ViewModels/Account/LoginViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "E-posta veya kullanıcı adı zorunludur.")]
        [Display(Name = "E-Posta veya Kullanıcı Adı")]
        public string EmailOrUsername { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
