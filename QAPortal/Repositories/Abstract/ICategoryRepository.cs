// Dosya: Repositories/Abstract/ICategoryRepository.cs
using QAPortal.Models.Entities;

namespace QAPortal.Repositories.Abstract
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<List<Category>> GetAllWithQuestionsAsync(string? search = null);
        Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
        Task<bool> HasQuestionsAsync(int categoryId);
    }
}
