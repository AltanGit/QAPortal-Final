using System.ComponentModel.DataAnnotations;

namespace QAPortal.Models.ViewModels.Account;

public class SetPasswordModel
{
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
    public string Password { get; set; } = "";
    [Required, Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor."), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
public class ChangePasswordModel : SetPasswordModel
{
    [Required, DataType(DataType.Password)] public string CurrentPassword { get; set; } = "";
}
public class ProfileModel
{
    [Required, StringLength(100, MinimumLength = 3)] public string FullName { get; set; } = "";
    [MaxLength(500)] public string? Bio { get; set; }
}
