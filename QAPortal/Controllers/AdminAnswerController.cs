using QAPortal.Services;
// Dosya: Controllers/AdminAnswerController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels.Admin;
using QAPortal.Models.ViewModels.Common;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminAnswerController : Controller
    {
        private readonly IAnswerRepository _answerRepository;
        private readonly AnswerService _service;

        public AdminAnswerController(IAnswerRepository answerRepository, AnswerService service)
        {
            _answerRepository = answerRepository;
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var answers = await _answerRepository.GetAllWithDetailsAsync();
            return View(MapToListViewModel(answers));
        }

        [HttpGet]
        public async Task<IActionResult> GetList(string? search, bool? isActive)
        {
            var answers = await _answerRepository.GetAllWithDetailsAsync(search, isActive);
            return Json(AjaxResponseViewModel.Ok("Cevaplar filtrelendi.", MapToListViewModel(answers)));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id) => Json(await _service.Change(id, AnswerAction.Visibility));

        [HttpPost]
        public async Task<IActionResult> ToggleAccepted(int id) => Json(await _service.Change(id, AnswerAction.Accept));

        [HttpPost]
        public async Task<IActionResult> Delete(int id) => Json(await _service.Change(id, AnswerAction.Delete));

        private static List<AnswerListItemViewModel> MapToListViewModel(List<Answer> answers)
        {
            return answers.Select(a => new AnswerListItemViewModel
            {
                Id = a.Id,
                Content = a.Content,
                QuestionId = a.QuestionId,
                QuestionTitle = a.Question.Title,
                AuthorName = a.User.FullName,
                VoteScore = a.Votes.Sum(v => v.Value),
                IsAccepted = a.IsAccepted,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt
            }).ToList();
        }
    }
}
