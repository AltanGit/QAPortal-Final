// Dosya: Repositories/Abstract/IQuestionRepository.cs
using QAPortal.Models.Entities;

namespace QAPortal.Repositories.Abstract
{
    public interface IQuestionRepository : IGenericRepository<Question>
    {
        Task<List<Question>> GetAllWithDetailsAsync(string? search = null, int? categoryId = null, bool? isApproved = null);
        Task<Question?> GetByIdWithDetailsAsync(int id);
        Task<List<Question>> GetRecentQuestionsAsync(int count = 5);
        Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
        Task UpdateQuestionTagsAsync(int questionId, List<int> tagIds);
        Task DeleteWithRelationsAsync(int questionId);
    }
}
