// Dosya: Controllers/AdminController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Models.ViewModels.Admin;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IQuestionRepository _questionRepository;
        private readonly IAnswerRepository _answerRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IReportRepository _reportRepository;

        public AdminController(
            IQuestionRepository questionRepository,
            IAnswerRepository answerRepository,
            IUserRepository userRepository,
            ICategoryRepository categoryRepository,
            ITagRepository tagRepository,
            IReportRepository reportRepository)
        {
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _userRepository = userRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
            _reportRepository = reportRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Stats() => Json(new
        {
            questions = await _questionRepository.CountAsync(),
            pending = await _questionRepository.CountAsync(q => !q.IsApproved),
            answers = await _answerRepository.CountAsync(),
            users = await _userRepository.CountAsync(),
            reports = await _reportRepository.GetPendingCountAsync()
        });

        public async Task<IActionResult> Index()
        {
            var recentQuestions = await _questionRepository.GetRecentQuestionsAsync(6);

            var model = new AdminDashboardViewModel
            {
                TotalQuestions = await _questionRepository.CountAsync(),
                PendingQuestions = await _questionRepository.CountAsync(q => !q.IsApproved),
                TotalAnswers = await _answerRepository.CountAsync(),
                TotalUsers = await _userRepository.CountAsync(),
                TotalCategories = await _categoryRepository.CountAsync(),
                TotalTags = await _tagRepository.CountAsync(),
                PendingReports = await _reportRepository.GetPendingCountAsync(),
                RecentQuestions = recentQuestions.Select(q => new RecentQuestionItemViewModel
                {
                    Id = q.Id,
                    Title = q.Title,
                    CategoryName = q.Category.Name,
                    AuthorName = q.User.FullName,
                    AnswerCount = q.Answers.Count,
                    ViewCount = q.ViewCount,
                    IsApproved = q.IsApproved,
                    IsSolved = q.IsSolved,
                    CreatedAt = q.CreatedAt
                }).ToList()
            };

            return View(model);
        }
    }
}
