// Dosya: Controllers/AdminTagController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Helpers;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels.Admin;
using QAPortal.Models.ViewModels.Common;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminTagController : Controller
    {
        private readonly ITagRepository _tagRepository;

        public AdminTagController(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<IActionResult> Index()
        {
            var tags = await _tagRepository.GetAllWithQuestionTagsAsync();
            return View(MapToListViewModel(tags));
        }

        [HttpGet]
        public async Task<IActionResult> GetList(string? search)
        {
            var tags = await _tagRepository.GetAllWithQuestionTagsAsync(search);
            return Json(AjaxResponseViewModel.Ok("Etiketler listelendi.", MapToListViewModel(tags)));
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var tag = await _tagRepository.GetByIdAsync(id);
            if (tag == null)
                return Json(AjaxResponseViewModel.Fail("Etiket bulunamadı."));

            var model = new TagFormViewModel
            {
                Id = tag.Id,
                Name = tag.Name,
                Description = tag.Description,
                IsActive = tag.IsActive
            };

            return Json(AjaxResponseViewModel.Ok("Etiket getirildi.", model));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TagFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Lütfen tüm alanları geçerli şekilde doldurun.";

                return Json(AjaxResponseViewModel.Fail(firstError));
            }

            var slug = SlugHelper.GenerateSlug(model.Name);
            if (string.IsNullOrWhiteSpace(slug) || slug.Length > 80)
                return Json(AjaxResponseViewModel.Fail("Geçerli bir etiket adı giriniz."));

            if (await _tagRepository.SlugExistsAsync(slug, model.Id > 0 ? model.Id : null))
                return Json(AjaxResponseViewModel.Fail("Bu etiket zaten kayıtlı."));

            if (model.Id == 0)
            {
                var entity = new Tag
                {
                    Name = model.Name.Trim().ToLowerInvariant(),
                    Slug = slug,
                    Description = model.Description?.Trim(),
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.Now
                };

                await _tagRepository.AddAsync(entity);
                await _tagRepository.SaveChangesAsync();

                return Json(AjaxResponseViewModel.Ok("Etiket başarıyla eklendi."));
            }
            else
            {
                var existing = await _tagRepository.GetByIdAsync(model.Id);
                if (existing == null)
                    return Json(AjaxResponseViewModel.Fail("Güncellenecek etiket bulunamadı."));

                existing.Name = model.Name.Trim().ToLowerInvariant();
                existing.Slug = slug;
                existing.Description = model.Description?.Trim();
                existing.IsActive = model.IsActive;
                existing.UpdatedAt = DateTime.Now;

                _tagRepository.Update(existing);
                await _tagRepository.SaveChangesAsync();

                return Json(AjaxResponseViewModel.Ok("Etiket başarıyla güncellendi."));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var tag = await _tagRepository.GetByIdAsync(id);
            if (tag == null)
                return Json(AjaxResponseViewModel.Fail("Etiket bulunamadı."));

            tag.IsActive = !tag.IsActive;
            tag.UpdatedAt = DateTime.Now;
            _tagRepository.Update(tag);
            await _tagRepository.SaveChangesAsync();

            var statusText = tag.IsActive ? "aktif edildi" : "pasife alındı";
            return Json(AjaxResponseViewModel.Ok($"Etiket {statusText}.", new { isActive = tag.IsActive }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var tag = await _tagRepository.GetByIdAsync(id);
            if (tag == null)
                return Json(AjaxResponseViewModel.Fail("Etiket bulunamadı."));

            _tagRepository.Delete(tag);
            await _tagRepository.SaveChangesAsync();

            return Json(AjaxResponseViewModel.Ok("Etiket başarıyla silindi."));
        }

        private static List<TagListItemViewModel> MapToListViewModel(List<Tag> tags)
        {
            return tags.Select(t => new TagListItemViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Slug = t.Slug,
                Description = t.Description,
                IsActive = t.IsActive,
                UsageCount = t.QuestionTags.Count,
                CreatedAt = t.CreatedAt
            }).ToList();
        }
    }
}
