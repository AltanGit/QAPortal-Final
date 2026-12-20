using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.SignalR;
using QAPortal.Models.ViewModels.Common;

namespace QAPortal.Hubs;

[Authorize(Roles = "Admin")]
public sealed class AdminHub : Hub { }

// Başarılı yazmalardan sonra yalnızca olay türünü yayınla.
// İçerik ve sayılar, güncel yetkiyi denetleyen MVC uç noktasından okunur.
public sealed class AdminEventFilter(IHubContext<AdminHub> hub, ILogger<AdminEventFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var done = await next();
        if (!HttpMethods.IsPost(context.HttpContext.Request.Method) || done.Exception != null) return;
        var route = context.RouteData.Values;
        var name = $"{route["controller"]}/{route["action"]}";
        var message = name switch
        {
            "Account/Register" => "Yeni bir üye katıldı.",
            "Question/Ask" => "Yeni soru onay bekliyor.",
            "Question/Edit" => "Düzenlenen soru onay bekliyor.",
            "Question/Reply" => "Yeni bir yanıt yayınlandı.",
            "Question/Report" => "Yeni bildirim inceleme bekliyor.",
            "Question/Accept" => "Bir sorunun çözüm durumu değişti.",
            "Question/RemoveAnswer" or "Question/Remove" => "Bir içerik kaldırıldı.",
            _ when name.StartsWith("Admin") => "Yönetim paneli güncellendi.",
            _ => null
        };
        if (message == null || done.Result is not (RedirectToActionResult or JsonResult { Value: AjaxResponseViewModel { Success: true } })) return;
        if (context.Controller is Controller c && c.TempData.ContainsKey("ErrorMessage")) return;
        try { await hub.Clients.All.SendAsync("PortalChanged", message); }
        catch (Exception ex) { logger.LogWarning(ex, "Canlı bildirim iletilemedi."); }
    }
}
