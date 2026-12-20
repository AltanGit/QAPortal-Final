// Dosya: Repositories/Concrete/TagRepository.cs
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
using QAPortal.Models.Entities;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Repositories.Concrete
{
    public class TagRepository : GenericRepository<Tag>, ITagRepository
    {
        public TagRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Tag>> GetAllWithQuestionTagsAsync(string? search = null)
        {
            var query = _dbSet
                .AsNoTracking()
                .Include(t => t.QuestionTags)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(term) ||
                    (t.Description != null && t.Description.ToLower().Contains(term)));
            }

            return await query
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
        {
            var normalized = slug.Trim().ToLower();
            return await _dbSet.AnyAsync(t =>
                t.Slug.ToLower() == normalized &&
                (!excludeId.HasValue || t.Id != excludeId.Value));
        }
    }
}
