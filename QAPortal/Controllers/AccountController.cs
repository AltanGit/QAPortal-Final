using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels.Account;

namespace QAPortal.Controllers;

public class AccountController(UserManager<AppUser> users, SignInManager<AppUser> signIn,
    IWebHostEnvironment environment) : Controller
{
    private async Task<AppUser?> InitialAdmin()
    {
        if (!environment.IsDevelopment() || HttpContext.Connection.RemoteIpAddress is not { } ip ||
            !IPAddress.IsLoopback(ip)) return null;
        var admin = await users.FindByNameAsync("admin");
        return admin is { IsActive: true, Role: "Admin", PasswordHash: null } ? admin : null;
    }

    [HttpGet]
    public async Task<IActionResult> Setup() =>
        await InitialAdmin() == null ? NotFound() : View(new SetPasswordModel());

    [HttpPost]
    public async Task<IActionResult> Setup(SetPasswordModel input)
    {
        var admin = await InitialAdmin();
        if (admin == null) return NotFound();
        if (!ModelState.IsValid) return View(input);
        var result = await users.AddPasswordAsync(admin, input.Password);
        if (!result.Succeeded) return Failed(result, input);
        await signIn.SignInAsync(admin, false);
        return RedirectToAction("Index", "Admin");
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        if (await InitialAdmin() != null) return RedirectToAction(nameof(Setup));
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel input)
    {
        if (!ModelState.IsValid) return View(input);
        var key = input.EmailOrUsername.Trim();
        var user = key.Contains('@') ? await users.FindByEmailAsync(key) : await users.FindByNameAsync(key);
        if (user is { IsActive: true, PasswordHash: not null })
        {
            var result = await signIn.PasswordSignInAsync(user, input.Password, input.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                if (Url.IsLocalUrl(input.ReturnUrl)) return LocalRedirect(input.ReturnUrl!);
                return RedirectToAction("Index", user.Role == "Admin" ? "Admin" : "Home");
            }
            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Çok fazla deneme yaptın. 10 dakika sonra tekrar dene.");
                return View(input);
            }
        }
        ModelState.AddModelError("", "Giriş bilgileri hatalı veya hesap kullanıma kapalı.");
        return View(input);
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel input)
    {
        if (!ModelState.IsValid) return View(input);
        var user = new AppUser { FullName = input.FullName.Trim(), Email = input.Email.Trim(), UserName = input.Username.Trim() };
        var result = await users.CreateAsync(user, input.Password);
        if (!result.Succeeded) return Failed(result, input);
        await signIn.SignInAsync(user, false);
        return RedirectToAction("Index", "Home");
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await users.GetUserAsync(User);
        return user == null ? Challenge() : View(new ProfileModel { FullName = user.FullName, Bio = user.Bio });
    }
    [Authorize, HttpPost]
    public async Task<IActionResult> Profile(ProfileModel input)
    {
        if (!ModelState.IsValid) return View(input);
        var user = await users.GetUserAsync(User);
        if (user == null) return Challenge();
        user.FullName = input.FullName.Trim();
        user.Bio = input.Bio?.Trim();
        var result = await users.UpdateAsync(user);
        if (!result.Succeeded) return Failed(result, input);
        TempData["SuccessMessage"] = "Profil güncellendi.";
        return RedirectToAction("Member", "Home", new { id = user.Id });
    }

    [Authorize, HttpGet]
    public IActionResult Password() => View(new ChangePasswordModel());

    [Authorize, HttpPost]
    public async Task<IActionResult> Password(ChangePasswordModel input)
    {
        if (!ModelState.IsValid) return View(input);
        var user = await users.GetUserAsync(User);
        if (user == null) return Challenge();
        var result = await users.ChangePasswordAsync(user, input.CurrentPassword, input.Password);
        if (!result.Succeeded) return Failed(result, input);
        await signIn.RefreshSignInAsync(user);
        TempData["SuccessMessage"] = "Parolan değiştirildi.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
    public IActionResult AccessDenied() { Response.StatusCode = 403; return View(); }

    private IActionResult Failed(IdentityResult result, object input)
    {
        foreach (var e in result.Errors)
            ModelState.AddModelError("", e.Code switch
            {
                "DuplicateEmail" => "Bu e-posta zaten kayıtlı.",
                "DuplicateUserName" => "Kullanıcı adı alınmış.",
                "PasswordMismatch" => "Mevcut parola hatalı.",
                "ConcurrencyFailure" => "Hesap güncellendi. Sayfayı yenile.",
                _ when e.Code?.StartsWith("Password") == true => "Parola en az 8 karakter, büyük ve küçük harf, rakam ve özel karakter içermeli.",
                _ => e.Description
            });
        return View(input);
    }
}
