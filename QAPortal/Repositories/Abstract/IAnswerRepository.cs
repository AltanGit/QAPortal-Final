// Dosya: Repositories/Abstract/IAnswerRepository.cs
using QAPortal.Models.Entities;

namespace QAPortal.Repositories.Abstract
{
    public interface IAnswerRepository : IGenericRepository<Answer>
    {
        Task<List<Answer>> GetAllWithDetailsAsync(string? search = null, bool? isActive = null);
        Task<Answer?> GetByIdWithDetailsAsync(int id);
        Task DeleteWithRelationsAsync(int answerId);
    }
}
