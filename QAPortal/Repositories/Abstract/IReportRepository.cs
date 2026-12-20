// Dosya: Repositories/Abstract/IReportRepository.cs
using QAPortal.Models.Entities;

namespace QAPortal.Repositories.Abstract
{
    public interface IReportRepository : IGenericRepository<Report>
    {
        Task<List<Report>> GetAllWithDetailsAsync(string? status = null);
        Task<int> GetPendingCountAsync();
    }
}
