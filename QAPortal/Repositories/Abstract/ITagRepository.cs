// Dosya: Repositories/Abstract/ITagRepository.cs
using QAPortal.Models.Entities;

namespace QAPortal.Repositories.Abstract
{
    public interface ITagRepository : IGenericRepository<Tag>
    {
        Task<List<Tag>> GetAllWithQuestionTagsAsync(string? search = null);
        Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
    }
}
