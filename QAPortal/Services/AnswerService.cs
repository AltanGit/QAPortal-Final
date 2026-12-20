using System.Data;
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
using QAPortal.Models.ViewModels.Common;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Services;

public enum AnswerAction { Accept, Visibility, Delete }

public class AnswerService(AppDbContext db, IAnswerRepository answers)
{
    // actorId yalnızca Admin yetkisi ile korunan controller'da boş bırakılır.
    public async Task<AjaxResponseViewModel> Change(int id, AnswerAction action, int? actorId = null)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var answer = await answers.GetByIdWithDetailsAsync(id);
        if (answer == null) return AjaxResponseViewModel.Fail("Yanıt bulunamadı.");
        var q = answer.Question;
        if (actorId.HasValue)
        {
            if (action == AnswerAction.Visibility ||
                (action == AnswerAction.Accept && (q.UserId != actorId || !q.IsActive || !q.IsApproved ||
                 !await db.Categories.AnyAsync(c => c.Id == q.CategoryId && c.IsActive))) ||
                (action == AnswerAction.Delete && answer.UserId != actorId))
                return AjaxResponseViewModel.Fail("Bu işlem için yetkin yok.");
        }
        string message;
        if (action == AnswerAction.Accept)
        {
            if (!answer.IsActive) return AjaxResponseViewModel.Fail("Gizli yanıt çözüm seçilemez.");
            if (!answer.IsAccepted)
            {
                var previous = await db.Answers.SingleOrDefaultAsync(a => a.QuestionId == q.Id && a.IsAccepted);
                if (previous != null)
                {
                    previous.IsAccepted = false;
                    await db.SaveChangesAsync();
                }
            }
            answer.IsAccepted = !answer.IsAccepted;
            q.IsSolved = answer.IsAccepted;
            message = q.IsSolved ? "Çözüm seçildi." : "Çözüm işareti kaldırıldı.";
        }
        else
        {
            if (answer.IsAccepted) q.IsSolved = answer.IsAccepted = false;
            if (action == AnswerAction.Delete)
            {
                await answers.DeleteWithRelationsAsync(id);
                message = "Yanıt silindi.";
            }
            else
            {
                answer.IsActive = !answer.IsActive;
                message = answer.IsActive ? "Yanıt yayında." : "Yanıt gizlendi.";
            }
        }
        q.UpdatedAt = DateTime.Now;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return AjaxResponseViewModel.Ok(message);
    }
}
