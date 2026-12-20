using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace QAPortal.Data.Identity;

// Yetki politikalarının tanıdığı sabit roller migration ile eklenir.
// Panelden rol adlarını değil, üyelerin rollerini yönetiyoruz.
public sealed class PortalRoleStore(AppDbContext db) : IQueryableRoleStore<IdentityRole>
{
    public IQueryable<IdentityRole> Roles => db.Roles;
    public void Dispose() { }
    public Task<IdentityRole?> FindByIdAsync(string id, CancellationToken ct) => Roles.SingleOrDefaultAsync(x => x.Id == id, ct);
    public Task<IdentityRole?> FindByNameAsync(string name, CancellationToken ct) => Roles.SingleOrDefaultAsync(x => x.NormalizedName == name, ct);
    public Task<string> GetRoleIdAsync(IdentityRole role, CancellationToken ct) => Task.FromResult(role.Id);
    public Task<string?> GetRoleNameAsync(IdentityRole role, CancellationToken ct) => Task.FromResult(role.Name);
    public Task<string?> GetNormalizedRoleNameAsync(IdentityRole role, CancellationToken ct) => Task.FromResult(role.NormalizedName);
    public Task SetRoleNameAsync(IdentityRole role, string? name, CancellationToken ct) { role.Name = name; return Task.CompletedTask; }
    public Task SetNormalizedRoleNameAsync(IdentityRole role, string? name, CancellationToken ct) { role.NormalizedName = name; return Task.CompletedTask; }
    private static Task<IdentityResult> Fixed() => Task.FromResult(IdentityResult.Failed(new IdentityError { Description = "Sistem rolleri sabittir." }));
    public Task<IdentityResult> CreateAsync(IdentityRole role, CancellationToken ct) => Fixed();
    public Task<IdentityResult> UpdateAsync(IdentityRole role, CancellationToken ct) => Fixed();
    public Task<IdentityResult> DeleteAsync(IdentityRole role, CancellationToken ct) => Fixed();
}
