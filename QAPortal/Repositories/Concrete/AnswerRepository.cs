// Dosya: Repositories/Concrete/AnswerRepository.cs
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
using QAPortal.Models.Entities;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Repositories.Concrete
{
    public class AnswerRepository : GenericRepository<Answer>, IAnswerRepository
    {
        public AnswerRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Answer>> GetAllWithDetailsAsync(string? search = null, bool? isActive = null)
        {
            var query = _dbSet
                .AsNoTracking()
                .Include(a => a.User)
                .Include(a => a.Question)
                .Include(a => a.Votes)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(a =>
                    a.Content.ToLower().Contains(term) ||
                    a.User.FullName.ToLower().Contains(term) ||
                    a.Question.Title.ToLower().Contains(term));
            }

            if (isActive.HasValue)
            {
                query = query.Where(a => a.IsActive == isActive.Value);
            }

            return await query
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<Answer?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Question)
                .Include(a => a.Votes)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task DeleteWithRelationsAsync(int answerId)
        {
            var answer = await _dbSet
                .Include(a => a.Votes)
                .Include(a => a.Reports)
                .FirstOrDefaultAsync(a => a.Id == answerId);

            if (answer == null)
            {
                return;
            }

            if (answer.Votes.Any()) _context.Votes.RemoveRange(answer.Votes);
            if (answer.Reports.Any()) _context.Reports.RemoveRange(answer.Reports);

            _dbSet.Remove(answer);
            await _context.SaveChangesAsync();
        }
    }
}
