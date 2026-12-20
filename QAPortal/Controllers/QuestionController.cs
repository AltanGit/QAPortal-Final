using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QAPortal.Helpers;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels;
using QAPortal.Repositories.Abstract;
using QAPortal.Services;

namespace QAPortal.Controllers;

[Authorize]
public class QuestionController(IPortalRepository portal, IQuestionRepository questions,
    ICategoryRepository categories, ITagRepository tags, IAnswerRepository answers,
    IReportRepository reports, AnswerService service) : Controller
{
    private int Viewer => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Detail(int id)
    {
        var model = await portal.DiscussionAsync(id, Viewer, User.IsInRole("Admin"));
        return model == null ? NotFound() : View(model);
    }

    private async Task<Editor> Options(Editor model)
    {
        model.Categories = (await categories.FindAsync(c => c.IsActive)).OrderBy(c => c.Name).ToList();
        model.Options = (await tags.FindAsync(t => t.IsActive)).OrderBy(t => t.Name).ToList();
        return model;
    }
    [HttpGet]
    public async Task<IActionResult> Ask() => View("Editor", await Options(new Editor()));
    [HttpPost]
    public Task<IActionResult> Ask(Editor model) { model.Id = 0; return Save(model, null); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var q = await questions.GetByIdWithDetailsAsync(id);
        if (q == null || !q.IsActive || q.UserId != Viewer) return NotFound();
        return View("Editor", await Options(new Editor { Id = q.Id, Title = q.Title, Content = q.Content,
            CategoryId = q.CategoryId, Tags = q.QuestionTags.Select(t => t.TagId).ToList() }));
    }
    [HttpPost]
    public async Task<IActionResult> Edit(Editor model)
    {
        var q = await questions.GetByIdAsync(model.Id);
        if (q == null || !q.IsActive || q.UserId != Viewer) return NotFound();
        return await Save(model, q);
    }
    private async Task<IActionResult> Save(Editor model, Question? existing)
    {
        await Options(model);
        if (!model.Categories.Any(c => c.Id == model.CategoryId))
            ModelState.AddModelError("", "Aktif bir kategori seç.");
        if (model.Tags.Count > 5 || model.Tags.Any(id => !model.Options.Any(t => t.Id == id)))
            ModelState.AddModelError("", "En fazla beş geçerli etiket seç.");
        if (!ModelState.IsValid) return View("Editor", model);
        var q = existing ?? new Question { UserId = Viewer };
        q.Title = model.Title.Trim();
        q.Content = model.Content.Trim();
        q.Slug = SlugHelper.QuestionSlug(q.Title);
        q.CategoryId = model.CategoryId;
        q.IsApproved = false;
        if (existing == null)
        {
            q.QuestionTags = model.Tags.Distinct().Select(id => new QuestionTag { TagId = id }).ToList();
            await questions.AddAsync(q);
            await questions.SaveChangesAsync();
        }
        else
        {
            q.UpdatedAt = DateTime.Now;
            await questions.UpdateQuestionTagsAsync(q.Id, model.Tags);
        }
        return Back(q.Id, "Sorun kaydedildi. Yönetici onayından sonra yayına girecek.");
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var q = await questions.GetByIdAsync(id);
        if (q == null || q.UserId != Viewer) return NotFound();
        if (await answers.AnyAsync(a => a.QuestionId == id)) return Back(id, "Yanıtı olan soruyu yalnızca yönetici silebilir.", false);
        await questions.DeleteWithRelationsAsync(id);
        TempData["SuccessMessage"] = "Soru silindi.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Reply(int id, string? content, int? answerId)
    {
        if (await portal.PublishedAsync(id) == null) return NotFound();
        if (content?.Trim().Length is null or < 10 or > 8000)
            return Back(id, "Yanıt 10–8000 karakter olmalı.", false);
        if (answerId.HasValue)
        {
            var a = await answers.GetByIdAsync(answerId.Value);
            if (a == null || a.UserId != Viewer || a.QuestionId != id || !a.IsActive) return NotFound();
            a.Content = content.Trim();
            a.UpdatedAt = DateTime.Now;
        }
        else await answers.AddAsync(new Answer { QuestionId = id, UserId = Viewer, Content = content.Trim() });
        await answers.SaveChangesAsync();
        return Back(id, answerId.HasValue ? "Yanıt güncellendi." : "Yanıtın yayınlandı.");
    }

    [HttpPost]
    public Task<IActionResult> Accept(int answerId) => Change(answerId, AnswerAction.Accept);
    [HttpPost]
    public Task<IActionResult> RemoveAnswer(int answerId) => Change(answerId, AnswerAction.Delete);
    private async Task<IActionResult> Change(int answerId, AnswerAction action)
    {
        var a = await answers.GetByIdAsync(answerId);
        if (a == null) return NotFound();
        var result = await service.Change(answerId, action, Viewer);
        if (!result.Success) return Forbid();
        return Back(a.QuestionId, result.Message);
    }

    [HttpPost]
    public async Task<IActionResult> Vote(int id, int? answerId, int value)
    {
        var total = await portal.VoteAsync(id, answerId, Viewer, value);
        if (total == null) return BadRequest();
        return Json(new { score = total });
    }

    [HttpPost]
    public async Task<IActionResult> Report(int id, int? answerId, string? reason)
    {
        if (await portal.PublishedAsync(id) == null ||
            (answerId.HasValue && !await answers.AnyAsync(a => a.Id == answerId && a.QuestionId == id && a.IsActive)))
            return NotFound();
        if (reason?.Trim().Length is null or < 5 or > 500) return Back(id, "Gerekçe 5–500 karakter olmalı.", false);
        int? questionId = answerId.HasValue ? null : id;
        if (await reports.AnyAsync(r => r.ReporterUserId == Viewer && r.Status == "Pending" && r.QuestionId == questionId && r.AnswerId == answerId))
            return Back(id, "Bu içerik için zaten açık bir bildirimin var.", false);
        await reports.AddAsync(new Report { ReporterUserId = Viewer, Reason = reason.Trim(), QuestionId = questionId, AnswerId = answerId });
        try { await reports.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        { return Back(id, "Bildirim zaten kaydedildi.", false); }
        return Back(id, "Bildirim yöneticiye iletildi.");
    }

    private IActionResult Back(int id, string message, bool success = true)
    {
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(Detail), new { id });
    }
}
