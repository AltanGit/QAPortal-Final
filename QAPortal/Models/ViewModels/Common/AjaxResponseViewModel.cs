// Dosya: Models/ViewModels/Common/AjaxResponseViewModel.cs
namespace QAPortal.Models.ViewModels.Common
{
    public class AjaxResponseViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }

        public static AjaxResponseViewModel Ok(string message, object? data = null) =>
            new() { Success = true, Message = message, Data = data };

        public static AjaxResponseViewModel Fail(string message, object? data = null) =>
            new() { Success = false, Message = message, Data = data };
    }
}
