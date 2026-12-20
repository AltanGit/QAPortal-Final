// Dosya: Repositories/Concrete/QuestionRepository.cs
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
using QAPortal.Models.Entities;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Repositories.Concrete
{
    public class QuestionRepository : GenericRepository<Question>, IQuestionRepository
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Question>> GetAllWithDetailsAsync(string? search = null, int? categoryId = null, bool? isApproved = null)
        {
            var query = _dbSet.AsSplitQuery()
                .AsNoTracking()
                .Include(q => q.User)
                .Include(q => q.Category)
                .Include(q => q.Answers)
                .Include(q => q.Votes)
                .Include(q => q.QuestionTags)
                    .ThenInclude(qt => qt.Tag)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(q =>
                    q.Title.ToLower().Contains(term) ||
                    q.Content.ToLower().Contains(term) ||
                    q.User.FullName.ToLower().Contains(term) ||
                    q.Category.Name.ToLower().Contains(term));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(q => q.CategoryId == categoryId.Value);
            }

            if (isApproved.HasValue)
            {
                query = query.Where(q => q.IsApproved == isApproved.Value);
            }

            return await query
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();
        }

        public async Task<Question?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet.AsSplitQuery()
                .Include(q => q.User)
                .Include(q => q.Category)
                .Include(q => q.Answers)
                    .ThenInclude(a => a.User)
                .Include(q => q.Votes)
                .Include(q => q.QuestionTags)
                    .ThenInclude(qt => qt.Tag)
                .FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task<List<Question>> GetRecentQuestionsAsync(int count = 5)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(q => q.User)
                .Include(q => q.Category)
                .Include(q => q.Answers)
                .OrderByDescending(q => q.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
        {
            var normalized = slug.Trim().ToLower();
            return await _dbSet.AnyAsync(q =>
                q.Slug.ToLower() == normalized &&
                (!excludeId.HasValue || q.Id != excludeId.Value));
        }

        public async Task UpdateQuestionTagsAsync(int questionId, List<int> tagIds)
        {
            var existingTags = await _context.QuestionTags
                .Where(qt => qt.QuestionId == questionId)
                .ToListAsync();

            _context.QuestionTags.RemoveRange(existingTags.Where(t => !tagIds.Contains(t.TagId)));

            if (tagIds != null && tagIds.Count > 0)
            {
                var distinctIds = tagIds.Distinct().Except(existingTags.Select(t => t.TagId));
                foreach (var tagId in distinctIds)
                {
                    await _context.QuestionTags.AddAsync(new QuestionTag
                    {
                        QuestionId = questionId,
                        TagId = tagId
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteWithRelationsAsync(int questionId)
        {
            var question = await _dbSet.AsSplitQuery()
                .Include(q => q.Votes)
                .Include(q => q.Reports)
                .Include(q => q.QuestionTags)
                .Include(q => q.Answers)
                    .ThenInclude(a => a.Votes)
                .Include(q => q.Answers)
                    .ThenInclude(a => a.Reports)
                .FirstOrDefaultAsync(q => q.Id == questionId);

            if (question == null)
            {
                return;
            }

            foreach (var answer in question.Answers)
            {
                if (answer.Votes.Any()) _context.Votes.RemoveRange(answer.Votes);
                if (answer.Reports.Any()) _context.Reports.RemoveRange(answer.Reports);
            }

            if (question.Votes.Any()) _context.Votes.RemoveRange(question.Votes);
            if (question.Reports.Any()) _context.Reports.RemoveRange(question.Reports);
            if (question.QuestionTags.Any()) _context.QuestionTags.RemoveRange(question.QuestionTags);

            _dbSet.Remove(question);
            await _context.SaveChangesAsync();
        }
    }
}
