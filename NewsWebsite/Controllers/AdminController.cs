using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsWebsite.Models;
using NewsWebsite.Services;

namespace NewsWebsite.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class AdminController : Controller
    {
        private readonly INewsService _newsService;
        private readonly IContactService _contactService;
        private readonly ITeamService _teamService;
        private readonly ICategoryService _categoryService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            INewsService newsService,
            IContactService contactService,
            ITeamService teamService,
            ICategoryService categoryService,
            ILogger<AdminController> logger)
        {
            _newsService = newsService;
            _contactService = contactService;
            _teamService = teamService;
            _categoryService = categoryService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var allNews = await _newsService.GetAllNewsAsync();
                var recentNews = allNews
                    .OrderByDescending(n => n.PublicationDate)
                    .Take(3)
                    .ToList();

                var dashboard = new AdminDashboardViewModel
                {
                    TotalNews = allNews.Count(),
                    UnreadMessages = (await _contactService.GetUnreadMessagesAsync()).Count(),
                    TotalTeamMembers = (await _teamService.GetAllTeamMembersAsync()).Count(),
                    RecentMessages = await _contactService.GetRecentMessagesAsync(5),
                    RecentNews = recentNews
                };

                return View(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading admin dashboard");
                TempData["ErrorMessage"] = "An error occurred while loading the dashboard.";
                return View();
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Messages()
        {
            var messages = await _contactService.GetAllMessagesAsync();
            return View(messages);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MessageDetails(int id)
        {
            var message = await _contactService.GetMessageByIdAsync(id);
            if (message == null)
                return NotFound();

            if (!message.IsRead)
            {
                message.IsRead = true;
                await _contactService.UpdateMessageAsync(message);
            }

            return View(message);
        }


        [HttpPost]
        public async Task<IActionResult> MarkMessageAsRead(int id)
        {
            try
            {
                await _contactService.MarkMessageAsReadAsync(id);
                TempData["SuccessMessage"] = "Message marked as read.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking message as read");
                TempData["ErrorMessage"] = "An error occurred while marking the message as read.";
            }

            return RedirectToAction("Messages");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            try
            {
                await _contactService.DeleteMessageAsync(id);
                TempData["SuccessMessage"] = "Message deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting message");
                TempData["ErrorMessage"] = "An error occurred while deleting the message.";
            }

            return RedirectToAction("Messages");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TeamManagement()
        {
            var teamMembers = await _teamService.GetAllTeamMembersAsync();
            return View(teamMembers);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult CreateTeamMember()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTeamMember(TeamMember teamMember)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _teamService.CreateTeamMemberAsync(teamMember);
                    TempData["SuccessMessage"] = "Team member created successfully.";
                    return RedirectToAction("TeamManagement");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating team member");
                    ModelState.AddModelError("", "An error occurred while creating the team member.");
                }
            }

            return View(teamMember);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> EditTeamMember(int id)
        {
            try
            {
                var member = await _teamService.GetTeamMemberByIdAsync(id);
                if (member == null)
                {
                    TempData["ErrorMessage"] = "Team member not found.";
                    return RedirectToAction("TeamManagement");
                }

                return View(member);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading team member for edit");
                TempData["ErrorMessage"] = "An error occurred while loading the team member.";
                return RedirectToAction("TeamManagement");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTeamMember(TeamMember model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _teamService.UpdateTeamMemberAsync(model);
                TempData["SuccessMessage"] = "Team member updated successfully.";
                return RedirectToAction("TeamManagement");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating team member");
                ModelState.AddModelError("", "An error occurred while updating the team member.");
                return View(model);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTeamMember(int id)
        {
            try
            {
                await _teamService.DeleteTeamMemberAsync(id);
                TempData["SuccessMessage"] = "Team member deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting team member");
                TempData["ErrorMessage"] = "An error occurred while deleting the team member.";
            }

            return RedirectToAction("TeamManagement");
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalNews { get; set; }
        public int UnreadMessages { get; set; }
        public int TotalTeamMembers { get; set; }
        public IEnumerable<ContactMessage> RecentMessages { get; set; }
        public List<News> RecentNews { get; internal set; }
    }
}
