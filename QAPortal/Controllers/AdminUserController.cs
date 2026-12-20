using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;
// Dosya: Controllers/AdminUserController.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels.Admin;
using QAPortal.Models.ViewModels.Common;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private readonly IUserRepository _userRepository;

        private readonly UserManager<AppUser> _users;
        private readonly RoleManager<IdentityRole> _roles;
        private readonly AppDbContext _db;

        public AdminUserController(IUserRepository userRepository, UserManager<AppUser> users, RoleManager<IdentityRole> roles, AppDbContext db)
        {
            _userRepository = userRepository;
            _users = users; _roles = roles; _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllWithStatsAsync();
            return View(MapToListViewModel(users));
        }

        [HttpGet]
        public async Task<IActionResult> GetList(string? search)
        {
            var users = await _userRepository.GetAllWithStatsAsync(search);
            return Json(AjaxResponseViewModel.Ok("Kullanıcılar listelendi.", MapToListViewModel(users)));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var currentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
            if (id == currentUserId)
                return Json(AjaxResponseViewModel.Fail("Kendi aktif yönetici hesabınızı pasife alamazsınız."));

            await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return Json(AjaxResponseViewModel.Fail("Kullanıcı bulunamadı."));

            if (user.IsActive && user.Role == "Admin" && !await OtherAdmin(id))
                return Json(AjaxResponseViewModel.Fail("Son aktif yönetici kapatılamaz."));
            user.IsActive = !user.IsActive;
            var result = await _users.UpdateSecurityStampAsync(user);
            if (!result.Succeeded) return Json(AjaxResponseViewModel.Fail("Hesap güncellenemedi."));
            await transaction.CommitAsync();

            var msg = user.IsActive ? "Kullanıcı hesabı aktifleştirildi." : "Kullanıcı hesabı pasife alındı.";
            return Json(AjaxResponseViewModel.Ok(msg, new { isActive = user.IsActive }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int id, string role)
        {
            if (role != "Admin" && role != "User")
                return Json(AjaxResponseViewModel.Fail("Geçersiz rol seçimi."));

            var currentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
            if (id == currentUserId && role != "Admin")
                return Json(AjaxResponseViewModel.Fail("Kendi yönetici rolünüzü düşüremezsiniz."));

            await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return Json(AjaxResponseViewModel.Fail("Kullanıcı bulunamadı."));

            if (!await _roles.RoleExistsAsync(role))
                return Json(AjaxResponseViewModel.Fail("Rol bulunamadı."));
            if (user.Role == role) return Json(AjaxResponseViewModel.Ok("Rol zaten seçili."));
            if (user.Role == "Admin" && user.IsActive && !await OtherAdmin(id))
                return Json(AjaxResponseViewModel.Fail("Son aktif yöneticinin rolü değiştirilemez."));
            var result = await _users.AddToRoleAsync(user, role);
            if (!result.Succeeded) return Json(AjaxResponseViewModel.Fail("Rol güncellenemedi."));
            await transaction.CommitAsync();

            return Json(AjaxResponseViewModel.Ok($"{user.FullName} kullanıcısının rolü '{role}' olarak güncellendi.", new { role = user.Role }));
        }

        private Task<bool> OtherAdmin(int id) => _db.Users.AnyAsync(u =>
            u.Id != id && u.IsActive && u.Role == "Admin" && u.PasswordHash != null);

        private static List<UserListItemViewModel> MapToListViewModel(List<AppUser> users)
        {
            return users.Select(u => new UserListItemViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Username = u.UserName!,
                Email = u.Email!,
                Role = u.Role,
                ReputationScore = u.ReputationScore,
                QuestionCount = u.Questions.Count,
                AnswerCount = u.Answers.Count,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            }).ToList();
        }
    }
}
