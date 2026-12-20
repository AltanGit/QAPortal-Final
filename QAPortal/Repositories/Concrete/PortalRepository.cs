using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Repositories.Concrete;

public class PortalRepository(AppDbContext db) : IPortalRepository
{
    private IQueryable<Question> Published => db.Questions.Where(q => q.IsActive && q.IsApproved && q.Category.IsActive);
    public Task<Question?> PublishedAsync(int id) => Published.SingleOrDefaultAsync(q => q.Id == id);
    public Task<List<Topic>> CategoriesAsync() => db.Categories.Where(c => c.IsActive).OrderBy(c => c.Name)
        .Select(c => new Topic(c.Id, c.Name, c.Description, c.Questions.Count(q => q.IsActive && q.IsApproved))).ToListAsync();
    public Task<List<Topic>> TagsAsync() => db.Tags.Where(t => t.IsActive)
        .OrderByDescending(t => t.QuestionTags.Count(x => x.Question.IsActive && x.Question.IsApproved && x.Question.Category.IsActive))
        .ThenBy(t => t.Name).Select(t => new Topic(t.Id, t.Name, t.Description,
            t.QuestionTags.Count(x => x.Question.IsActive && x.Question.IsApproved && x.Question.Category.IsActive))).ToListAsync();

    private static Task<List<QuestionRow>> Rows(IQueryable<Question> source) =>
        source.AsNoTracking().Select(q => new QuestionRow(q.Id, q.Title, q.Content.Length > 185 ? q.Content.Substring(0, 185) + "…" : q.Content,
            q.ViewCount, q.Votes.Sum(v => v.Value), q.Answers.Count(a => a.IsActive), q.IsSolved,
            q.IsApproved, q.IsActive && q.Category.IsActive, q.CreatedAt, q.User.FullName, q.UserId,
            q.Category.Name, q.CategoryId, q.QuestionTags.Where(x => x.Tag.IsActive).OrderBy(x => x.Tag.Name)
                .Select(x => new Topic(x.TagId, x.Tag.Name, null, 0)).ToList())).ToListAsync();

    public async Task<Feed> FeedAsync(string? search, int? category, int? tag, string sort, int page)
    {
        var query = Published;
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(q => q.Title.Contains(search) || q.Content.Contains(search) ||
                q.User.FullName.Contains(search) || q.QuestionTags.Any(t => t.Tag.IsActive && t.Tag.Name.Contains(search)));
        }
        if (category.HasValue) query = query.Where(q => q.CategoryId == category);
        if (tag.HasValue) query = query.Where(q => q.QuestionTags.Any(x => x.TagId == tag && x.Tag.IsActive));
        if (sort == "open") query = query.Where(q => !q.Answers.Any(a => a.IsActive));
        if (sort == "solved") query = query.Where(q => q.IsSolved);
        var count = await query.CountAsync();
        const int size = 8;
        int pages = Math.Max(1, (count + size - 1) / size);
        page = Math.Clamp(page, 1, pages);
        var ordered = sort == "popular"
            ? query.OrderByDescending(q => q.Votes.Sum(v => v.Value)).ThenByDescending(q => q.ViewCount).ThenByDescending(q => q.Id)
            : query.OrderByDescending(q => q.CreatedAt).ThenByDescending(q => q.Id);
        return new Feed(await Rows(ordered.Skip((page - 1) * size).Take(size)), count,
            await CategoriesAsync(), await TagsAsync(), search, category, tag, sort, page, pages,
            await db.Users.CountAsync(u => u.IsActive), await Published.SelectMany(q => q.Answers).CountAsync(a => a.IsActive));
    }

    public async Task<MemberPage?> MemberAsync(int id, int viewer)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return null;
        var mine = id == viewer;
        var list = mine ? db.Questions.AsQueryable() : Published;
        return new MemberPage(user, await Rows(list.Where(q => q.UserId == id).OrderByDescending(q => q.CreatedAt)),
            await db.Answers.AsNoTracking().Include(a => a.Question).Where(a => a.UserId == id && a.IsActive &&
                a.Question.IsApproved && a.Question.IsActive && a.Question.Category.IsActive)
            .OrderByDescending(a => a.CreatedAt).ToListAsync(), mine);
    }

    public async Task<Discussion?> DiscussionAsync(int id, int viewer, bool admin)
    {
        var item = await db.Questions.AsSplitQuery().AsNoTracking()
            .Where(q => q.Id == id && (admin || q.UserId == viewer || (q.IsApproved && q.IsActive && q.Category.IsActive)))
            .Include(q => q.User).Include(q => q.Category).Include(q => q.Votes)
            .Include(q => q.QuestionTags.Where(t => t.Tag.IsActive)).ThenInclude(t => t.Tag)
            .Include(q => q.Answers.Where(a => a.IsActive)).ThenInclude(a => a.User)
            .Include(q => q.Answers.Where(a => a.IsActive)).ThenInclude(a => a.Votes)
            .SingleOrDefaultAsync();
        if (item == null) return null;
        bool published = item.IsActive && item.IsApproved && item.Category.IsActive;
        if (published)
        {
            await Published.Where(q => q.Id == id).ExecuteUpdateAsync(s => s.SetProperty(q => q.ViewCount, q => q.ViewCount + 1));
            item.ViewCount++;
        }
        return new Discussion(item, viewer, published);
    }

    public async Task<int?> VoteAsync(int id, int? answerId, int userId, int value)
    {
        if (value is not (1 or -1)) return null;
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var question = await PublishedAsync(id);
        if (question == null) return null;
        if (answerId == null && question.UserId == userId) return null;
        if (answerId != null && !await db.Answers.AnyAsync(a => a.Id == answerId && a.QuestionId == id && a.IsActive && a.UserId != userId))
            return null;
        int? questionId = answerId == null ? id : null;
        var target = db.Votes.Where(v => v.AnswerId == answerId && v.QuestionId == questionId);
        var vote = await target.SingleOrDefaultAsync(v => v.UserId == userId);
        if (vote == null)
            db.Votes.Add(new Vote { QuestionId = questionId, AnswerId = answerId, UserId = userId, Value = value });
        else if (vote.Value == value) db.Votes.Remove(vote);
        else vote.Value = value;
        await db.SaveChangesAsync();
        int total = await target.SumAsync(v => v.Value);
        await tx.CommitAsync();
        return total;
    }
}
