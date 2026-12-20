// Dosya: Repositories/Concrete/UserRepository.cs
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
using QAPortal.Models.Entities;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Repositories.Concrete
{
    public class UserRepository : GenericRepository<AppUser>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<AppUser?> GetByEmailAsync(string email)
        {
            var normalized = email.Trim().ToLower();
            return await _dbSet.FirstOrDefaultAsync(u => u.Email!.ToLower() == normalized);
        }

        public async Task<AppUser?> GetByUsernameAsync(string username)
        {
            var normalized = username.Trim().ToLower();
            return await _dbSet.FirstOrDefaultAsync(u => u.UserName!.ToLower() == normalized);
        }

        public async Task<AppUser?> GetByEmailOrUsernameAsync(string emailOrUsername)
        {
            var normalized = emailOrUsername.Trim().ToLower();
            return await _dbSet.FirstOrDefaultAsync(u =>
                u.Email!.ToLower() == normalized || u.UserName!.ToLower() == normalized);
        }

        public async Task<List<AppUser>> GetAllWithStatsAsync(string? search = null)
        {
            var query = _dbSet
                .AsNoTracking()
                .Include(u => u.Questions)
                .Include(u => u.Answers)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(term) ||
                    u.UserName!.ToLower().Contains(term) ||
                    u.Email!.ToLower().Contains(term));
            }

            return await query
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }
    }
}
