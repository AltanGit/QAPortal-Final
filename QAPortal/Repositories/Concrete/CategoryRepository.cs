// Dosya: Repositories/Concrete/CategoryRepository.cs
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
using QAPortal.Models.Entities;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Repositories.Concrete
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Category>> GetAllWithQuestionsAsync(string? search = null)
        {
            var query = _dbSet
                .AsNoTracking()
                .Include(c => c.Questions)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    (c.Description != null && c.Description.ToLower().Contains(term)));
            }

            return await query
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
        {
            var normalized = slug.Trim().ToLower();
            return await _dbSet.AnyAsync(c =>
                c.Slug.ToLower() == normalized &&
                (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public async Task<bool> HasQuestionsAsync(int categoryId)
        {
            return await _context.Questions.AnyAsync(q => q.CategoryId == categoryId);
        }
    }
}
