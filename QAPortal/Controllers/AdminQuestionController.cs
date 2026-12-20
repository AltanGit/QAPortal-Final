// Dosya: Controllers/AdminQuestionController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QAPortal.Helpers;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels.Admin;
using QAPortal.Models.ViewModels.Common;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminQuestionController : Controller
    {
        private readonly IQuestionRepository _questionRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITagRepository _tagRepository;

        public AdminQuestionController(
            IQuestionRepository questionRepository,
            ICategoryRepository categoryRepository,
            ITagRepository tagRepository)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
        }

        public async Task<IActionResult> Index(string? search, int? categoryId, bool? isApproved)
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            var questions = await _questionRepository.GetAllWithDetailsAsync(search, categoryId, isApproved);
            return View(MapToListViewModel(questions));
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? search, int? categoryId, bool? isApproved)
        {
            var questions = await _questionRepository.GetAllWithDetailsAsync(search, categoryId, isApproved);
            return Json(AjaxResponseViewModel.Ok("Sorular filtrelendi.", MapToListViewModel(questions)));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var question = await _questionRepository.GetByIdWithDetailsAsync(id);
            if (question == null)
            {
                TempData["ErrorMessage"] = "Soru bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var model = new QuestionEditViewModel
            {
                Id = question.Id,
                Title = question.Title,
                Content = question.Content,
                CategoryId = question.CategoryId,
                SelectedTagIds = question.QuestionTags.Select(qt => qt.TagId).ToList(),
                IsApproved = question.IsApproved,
                IsSolved = question.IsSolved,
                IsActive = question.IsActive
            };

            await PopulateDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(QuestionEditViewModel model)
        {
            if (!await _categoryRepository.AnyAsync(c => c.Id == model.CategoryId) ||
                (model.SelectedTagIds.Count > 0 && (await _tagRepository.FindAsync(t => model.SelectedTagIds.Contains(t.Id))).Count != model.SelectedTagIds.Distinct().Count()))
                ModelState.AddModelError("", "Kategori veya etiket bulunamadı.");
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model);
                return View(model);
            }

            var question = await _questionRepository.GetByIdAsync(model.Id);
            if (question == null)
            {
                TempData["ErrorMessage"] = "Güncellenecek soru bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var newSlug = SlugHelper.QuestionSlug(model.Title);
            if (await _questionRepository.SlugExistsAsync(newSlug, question.Id))
            {
                newSlug = $"{newSlug}-{question.Id}";
            }

            question.Title = model.Title.Trim();
            question.Slug = newSlug;
            question.Content = model.Content.Trim();
            question.CategoryId = model.CategoryId;
            question.IsApproved = model.IsApproved;

            question.IsActive = model.IsActive;
            question.UpdatedAt = DateTime.Now;

            await _questionRepository.UpdateQuestionTagsAsync(question.Id, model.SelectedTagIds);

            TempData["SuccessMessage"] = "Soru başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleApprove(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                return Json(AjaxResponseViewModel.Fail("Soru bulunamadı."));

            question.IsApproved = !question.IsApproved;
            question.UpdatedAt = DateTime.Now;
            _questionRepository.Update(question);
            await _questionRepository.SaveChangesAsync();

            var msg = question.IsApproved ? "Soru onaylandı ve yayına alındı." : "Soru onayı kaldırıldı.";
            return Json(AjaxResponseViewModel.Ok(msg, new { isApproved = question.IsApproved }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
                return Json(AjaxResponseViewModel.Fail("Soru bulunamadı."));

            question.IsActive = !question.IsActive;
            question.UpdatedAt = DateTime.Now;
            _questionRepository.Update(question);
            await _questionRepository.SaveChangesAsync();

            var msg = question.IsActive ? "Soru aktif edildi." : "Soru gizlendi (pasif).";
            return Json(AjaxResponseViewModel.Ok(msg, new { isActive = question.IsActive }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _questionRepository.AnyAsync(q => q.Id == id);
            if (!exists)
                return Json(AjaxResponseViewModel.Fail("Soru bulunamadı."));

            await _questionRepository.DeleteWithRelationsAsync(id);
            return Json(AjaxResponseViewModel.Ok("Soru ve bağlı kayıtları başarıyla silindi."));
        }

        private async Task PopulateDropdownsAsync(QuestionEditViewModel model)
        {
            var categories = await _categoryRepository.GetAllAsync();
            var tags = await _tagRepository.GetAllAsync();

            model.Categories = categories
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            model.AvailableTags = tags
                .OrderBy(t => t.Name)
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name })
                .ToList();
        }

        private static List<QuestionListItemViewModel> MapToListViewModel(List<Question> questions)
        {
            return questions.Select(q => new QuestionListItemViewModel
            {
                Id = q.Id,
                Title = q.Title,
                CategoryName = q.Category.Name,
                AuthorName = q.User.FullName,
                AnswerCount = q.Answers.Count,
                ViewCount = q.ViewCount,
                VoteScore = q.Votes.Sum(v => v.Value),
                IsSolved = q.IsSolved,
                IsApproved = q.IsApproved,
                IsActive = q.IsActive,
                Tags = q.QuestionTags.Select(qt => qt.Tag.Name).ToList(),
                CreatedAt = q.CreatedAt
            }).ToList();
        }
    }
}
