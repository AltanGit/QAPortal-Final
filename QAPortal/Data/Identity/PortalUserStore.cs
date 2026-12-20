using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QAPortal.Models.Entities;

namespace QAPortal.Data.Identity;

// Eski Users tablosunu ve sayısal birincil anahtarlarını Identity ile kullanır.
// Kimlik doğrulama, parola özeti ve çerezler Identity yöneticilerine aittir.
public sealed class PortalUserStore(AppDbContext db, IdentityErrorDescriber errors) :
    IUserPasswordStore<AppUser>, IUserEmailStore<AppUser>, IUserSecurityStampStore<AppUser>,
    IUserRoleStore<AppUser>, IUserLockoutStore<AppUser>
{
    public void Dispose() { } // DbContext yaşam döngüsünü DI yönetir.

    public Task<AppUser?> FindByIdAsync(string id, CancellationToken ct) =>
        int.TryParse(id, out int key) ? db.Users.SingleOrDefaultAsync(u => u.Id == key, ct) : Task.FromResult<AppUser?>(null);
    public Task<AppUser?> FindByNameAsync(string name, CancellationToken ct) =>
        db.Users.SingleOrDefaultAsync(u => u.NormalizedUserName == name, ct);
    public Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct) =>
        db.Users.SingleOrDefaultAsync(u => u.NormalizedEmail == email, ct);

    public Task<IdentityResult> CreateAsync(AppUser user, CancellationToken ct)
    {
        db.Users.Add(user);
        return SaveAsync(ct);
    }
    public Task<IdentityResult> DeleteAsync(AppUser user, CancellationToken ct)
    {
        db.Users.Remove(user);
        return SaveAsync(ct);
    }
    public Task<IdentityResult> UpdateAsync(AppUser user, CancellationToken ct)
    {
        if (db.Entry(user).State == EntityState.Detached) db.Users.Update(user);
        user.ConcurrencyStamp = Guid.NewGuid().ToString();
        user.UpdatedAt = DateTime.Now;
        return SaveAsync(ct);
    }
    private async Task<IdentityResult> SaveAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return IdentityResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            db.ChangeTracker.Clear();
            return IdentityResult.Failed(errors.ConcurrencyFailure());
        }
        catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            db.ChangeTracker.Clear();
            return IdentityResult.Failed(new IdentityError { Description = "Kullanıcı adı veya e-posta zaten kayıtlı." });
        }
    }

    // Portalda her üyeye bir rol atanır. Rol değişimi tek UPDATE ile gerçekleşir.
    public async Task AddToRoleAsync(AppUser u, string role, CancellationToken ct)
    {
        u.Role = await db.Roles.Where(r => r.NormalizedName == role).Select(r => r.Id).SingleAsync(ct);
        u.SecurityStamp = Guid.NewGuid().ToString();
    }
    public async Task RemoveFromRoleAsync(AppUser u, string role, CancellationToken ct)
    {
        if (await IsInRoleAsync(u, role, ct)) await AddToRoleAsync(u, "USER", ct);
    }
    public Task<IList<string>> GetRolesAsync(AppUser u, CancellationToken ct) =>
        Task.FromResult<IList<string>>(new[] { u.Role });
    public Task<bool> IsInRoleAsync(AppUser u, string role, CancellationToken ct) =>
        db.Roles.AnyAsync(r => r.Id == u.Role && r.NormalizedName == role, ct);
    public async Task<IList<AppUser>> GetUsersInRoleAsync(string role, CancellationToken ct) =>
        await db.Users.Where(u => db.Roles.Any(r => r.Id == u.Role && r.NormalizedName == role)).ToListAsync(ct);
    public Task<string> GetUserIdAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.Id.ToString());
    public Task<string?> GetUserNameAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.UserName);
    public Task<string?> GetNormalizedUserNameAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.NormalizedUserName);
    public Task<string?> GetEmailAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.Email);
    public Task<string?> GetNormalizedEmailAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.NormalizedEmail);
    public Task<bool> GetEmailConfirmedAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.EmailConfirmed);
    public Task<string?> GetPasswordHashAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.PasswordHash);
    public Task<bool> HasPasswordAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.PasswordHash != null);
    public Task<string?> GetSecurityStampAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.SecurityStamp);
    public Task<DateTimeOffset?> GetLockoutEndDateAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.LockoutEnd);
    public Task<bool> GetLockoutEnabledAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.LockoutEnabled);
    public Task<int> GetAccessFailedCountAsync(AppUser u, CancellationToken ct) => Task.FromResult(u.AccessFailedCount);
    public Task<int> IncrementAccessFailedCountAsync(AppUser u, CancellationToken ct) => Task.FromResult(++u.AccessFailedCount);
    public Task ResetAccessFailedCountAsync(AppUser u, CancellationToken ct) { u.AccessFailedCount = 0; return Task.CompletedTask; }
    public Task SetLockoutEnabledAsync(AppUser u, bool value, CancellationToken ct) { u.LockoutEnabled = value; return Task.CompletedTask; }
    public Task SetLockoutEndDateAsync(AppUser u, DateTimeOffset? date, CancellationToken ct) { u.LockoutEnd = date; return Task.CompletedTask; }
    public Task SetSecurityStampAsync(AppUser u, string stamp, CancellationToken ct) { u.SecurityStamp = stamp; return Task.CompletedTask; }
    public Task SetPasswordHashAsync(AppUser u, string? hash, CancellationToken ct) { u.PasswordHash = hash; return Task.CompletedTask; }
    public Task SetEmailConfirmedAsync(AppUser u, bool value, CancellationToken ct) { u.EmailConfirmed = value; return Task.CompletedTask; }
    public Task SetNormalizedEmailAsync(AppUser u, string? email, CancellationToken ct) { u.NormalizedEmail = email; return Task.CompletedTask; }
    public Task SetEmailAsync(AppUser u, string? email, CancellationToken ct) { u.Email = email; return Task.CompletedTask; }
    public Task SetNormalizedUserNameAsync(AppUser u, string? name, CancellationToken ct) { u.NormalizedUserName = name; return Task.CompletedTask; }
    public Task SetUserNameAsync(AppUser u, string? name, CancellationToken ct) { u.UserName = name; return Task.CompletedTask; }
}
