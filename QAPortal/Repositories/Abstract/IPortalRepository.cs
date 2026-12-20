using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels;

namespace QAPortal.Repositories.Abstract;

public interface IPortalRepository
{
    Task<Feed> FeedAsync(string? search, int? category, int? tag, string sort, int page);
    Task<MemberPage?> MemberAsync(int id, int viewer);
    Task<Discussion?> DiscussionAsync(int id, int viewer, bool admin);
    Task<Question?> PublishedAsync(int id);
    Task<List<Topic>> CategoriesAsync();
    Task<List<Topic>> TagsAsync();
    Task<int?> VoteAsync(int id, int? answerId, int userId, int value);
}
