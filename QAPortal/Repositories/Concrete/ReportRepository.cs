// Dosya: Repositories/Concrete/ReportRepository.cs
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
using QAPortal.Models.Entities;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Repositories.Concrete
{
    public class ReportRepository : GenericRepository<Report>, IReportRepository
    {
        public ReportRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Report>> GetAllWithDetailsAsync(string? status = null)
        {
            var query = _dbSet
                .AsNoTracking()
                .Include(r => r.ReporterUser)
                .Include(r => r.Question)
                .Include(r => r.Answer)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.Status == status);
            }

            return await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetPendingCountAsync()
        {
            return await _dbSet.CountAsync(r => r.Status == "Pending");
        }
    }
}
