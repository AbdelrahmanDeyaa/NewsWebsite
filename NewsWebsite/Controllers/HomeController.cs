using Microsoft.AspNetCore.Mvc;
using NewsWebsite.Models;
using NewsWebsite.Services;
using NewsWebsite.ViewModels;

namespace NewsWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly INewsService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly ITeamService _teamService;
        private readonly IContactService _contactService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(INewsService newsService, 
            ICategoryService categoryService,
            ITeamService teamService,
            IContactService contactService,
            ILogger<HomeController> logger)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _teamService = teamService;
            _contactService = contactService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var featuredNews = await _newsService.GetFeaturedNewsAsync();
                var latestNews = await _newsService.GetLatestNewsAsync(10);
                var categories = await _categoryService.GetAllCategoriesAsync();
                var teamMembers = await _teamService.GetActiveTeamMembersAsync();


                var viewModel = new HomeViewModel
                {
                    FeaturedNews = featuredNews,
                    LatestNews = latestNews,
                    Categories = categories,
                    TeamMembers = teamMembers
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading homepage");
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CategoriesDropdown()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return PartialView("_CategoriesDropdown", categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToArray();
                return Json(new { success = false, error = string.Join("; ", errors) });
            }
            try
            {
                var message = new ContactMessage
                {
                    Name = model.Name,
                    Email = model.Email,
                    Subject = model.Subject,
                    Message = model.Message,
                    SubmittedAt = DateTime.Now,
                    IsRead = false
                };

                await _contactService.CreateMessageAsync(message);
                TempData["SuccessMessage"] = "Your message has been sent successfully!";
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting contact form");
                return Json(new { success = false, error = "An error occurred while sending your message." });
            }
        }

        public async Task<IActionResult> Team()
        {
            var teamMembers = await _teamService.GetActiveTeamMembersAsync();
            return PartialView("_TeamModal", teamMembers);
        }
    }
}
