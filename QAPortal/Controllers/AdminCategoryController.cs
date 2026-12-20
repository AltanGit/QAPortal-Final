// Dosya: Controllers/AdminCategoryController.cs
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
    public class AdminCategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        public AdminCategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllWithQuestionsAsync();
            var model = MapToListViewModel(categories);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetList(string? search)
        {
            var categories = await _categoryRepository.GetAllWithQuestionsAsync(search);
            var model = MapToListViewModel(categories);
            return Json(AjaxResponseViewModel.Ok("Kategoriler listelendi.", model));
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return Json(AjaxResponseViewModel.Fail("Kategori bulunamadı."));

            var model = new CategoryFormViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IconClass = category.IconClass,
                IsActive = category.IsActive
            };

            return Json(AjaxResponseViewModel.Ok("Kategori getirildi.", model));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CategoryFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Lütfen tüm alanları geçerli şekilde doldurun.";

                return Json(AjaxResponseViewModel.Fail(firstError));
            }

            var baseSlug = SlugHelper.GenerateSlug(model.Name);
            if (string.IsNullOrWhiteSpace(baseSlug) || baseSlug.Length > 120)
                return Json(AjaxResponseViewModel.Fail("Geçerli bir kategori adı giriniz."));

            if (await _categoryRepository.SlugExistsAsync(baseSlug, model.Id > 0 ? model.Id : null))
                return Json(AjaxResponseViewModel.Fail("Bu isimde bir kategori zaten mevcut."));

            var iconClass = string.IsNullOrWhiteSpace(model.IconClass)
                ? "bi bi-folder2-open"
                : model.IconClass.Trim();

            if (model.Id == 0)
            {
                var entity = new Category
                {
                    Name = model.Name.Trim(),
                    Slug = baseSlug,
                    Description = model.Description?.Trim(),
                    IconClass = iconClass,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.Now
                };

                await _categoryRepository.AddAsync(entity);
                await _categoryRepository.SaveChangesAsync();

                return Json(AjaxResponseViewModel.Ok("Kategori başarıyla eklendi."));
            }
            else
            {
                var existing = await _categoryRepository.GetByIdAsync(model.Id);
                if (existing == null)
                    return Json(AjaxResponseViewModel.Fail("Güncellenecek kategori bulunamadı."));

                existing.Name = model.Name.Trim();
                existing.Slug = baseSlug;
                existing.Description = model.Description?.Trim();
                existing.IconClass = iconClass;
                existing.IsActive = model.IsActive;
                existing.UpdatedAt = DateTime.Now;

                _categoryRepository.Update(existing);
                await _categoryRepository.SaveChangesAsync();

                return Json(AjaxResponseViewModel.Ok("Kategori başarıyla güncellendi."));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return Json(AjaxResponseViewModel.Fail("Kategori bulunamadı."));

            category.IsActive = !category.IsActive;
            category.UpdatedAt = DateTime.Now;
            _categoryRepository.Update(category);
            await _categoryRepository.SaveChangesAsync();

            var statusText = category.IsActive ? "aktif edildi" : "pasife alındı";
            return Json(AjaxResponseViewModel.Ok($"Kategori {statusText}.", new { isActive = category.IsActive }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return Json(AjaxResponseViewModel.Fail("Kategori bulunamadı."));

            if (await _categoryRepository.HasQuestionsAsync(id))
            {
                return Json(AjaxResponseViewModel.Fail(
                    "Bu kategoriye bağlı sorular bulunduğu için silinemez. Önce soruları başka kategoriye taşıyın veya kategoriyi pasife alın."));
            }

            _categoryRepository.Delete(category);
            await _categoryRepository.SaveChangesAsync();

            return Json(AjaxResponseViewModel.Ok("Kategori kalıcı olarak silindi."));
        }

        private static List<CategoryListItemViewModel> MapToListViewModel(List<Category> categories)
        {
            return categories.Select(c => new CategoryListItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                IconClass = c.IconClass,
                IsActive = c.IsActive,
                QuestionCount = c.Questions.Count,
                CreatedAt = c.CreatedAt
            }).ToList();
        }
    }
}
