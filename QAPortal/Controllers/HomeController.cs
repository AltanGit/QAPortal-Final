using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers;

public class HomeController(IPortalRepository portal) : Controller
{
    public async Task<IActionResult> Index(string? search, int? category, int? tag, string sort = "new", int page = 1) =>
        View(await portal.FeedAsync(search, category, tag, sort, page));

    public async Task<IActionResult> Categories() => View("Topics", await portal.CategoriesAsync());
    public async Task<IActionResult> Tags() => View("Topics", await portal.TagsAsync());

    public async Task<IActionResult> Member(int id)
    {
        var model = await portal.MemberAsync(id, int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0"));
        return model == null ? NotFound() : View(model);
    }

    [IgnoreAntiforgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Error() => View();
}
