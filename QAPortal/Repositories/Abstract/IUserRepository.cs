// Dosya: Repositories/Abstract/IUserRepository.cs
using QAPortal.Models.Entities;

namespace QAPortal.Repositories.Abstract
{
    public interface IUserRepository : IGenericRepository<AppUser>
    {
        Task<AppUser?> GetByEmailAsync(string email);
        Task<AppUser?> GetByUsernameAsync(string username);
        Task<AppUser?> GetByEmailOrUsernameAsync(string emailOrUsername);
        Task<List<AppUser>> GetAllWithStatsAsync(string? search = null);
    }
}
