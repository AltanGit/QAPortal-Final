using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers;

[Authorize(Roles = "Admin")]
public class AdminReportController(IReportRepository reports) : Controller
{
    public async Task<IActionResult> Index(string? status = "Pending")
    {
        ViewBag.Filter = status;
        return View(await reports.GetAllWithDetailsAsync(status is "Reviewed" or "Dismissed" or "Pending" ? status : null));
    }

    [HttpPost]
    public async Task<IActionResult> Resolve(int id, string status, string? note)
    {
        var item = await reports.GetByIdAsync(id);
        if (item == null || status is not ("Reviewed" or "Dismissed") || note?.Length > 500) return BadRequest();
        item.Status = status;
        item.AdminNote = note?.Trim();
        item.UpdatedAt = DateTime.Now;
        await reports.SaveChangesAsync();
        TempData["SuccessMessage"] = "İnceleme kaydedildi.";
        return RedirectToAction(nameof(Index));
    }
}
