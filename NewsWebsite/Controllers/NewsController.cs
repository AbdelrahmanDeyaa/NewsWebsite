using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NewsWebsite.Models;
using NewsWebsite.Repositories;
using NewsWebsite.Services;
using NewsWebsite.ViewModels;
using System.Security.Claims;

namespace NewsWebsite.Controllers
{
    [Authorize(Roles = "Editor,Admin")]
    public class NewsController : Controller
    {
        private readonly INewsService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly ILogger<NewsController> _logger;

        public NewsController(INewsService newsService, ICategoryService categoryService, ILogger<NewsController> logger)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _logger = logger;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var news = await _newsService.GetLatestNewsAsync(20);
            return View(news);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var news = await _newsService.GetNewsByIdAsync(id);
            if (news == null)
            {
                return NotFound();
            }

            var viewModel = new NewsDetailsViewModel
            {
                Id = news.Id,
                Title = news.Title,
                Content = news.Content,
                Summary = news.Summary,
                ImageUrl = news.ImageUrl,
                PublicationDate = news.PublicationDate,
                CategoryName = news.Category?.Name,
                CategoryColor = news.Category?.Color,
                AuthorName = news.Author?.FullName,
                AuthorProfilePicture = news.Author?.ProfilePicture,
                RelatedNews = await _newsService.GetRelatedNewsAsync(news.Id) ?? new List<News>()
            };
            return View(viewModel);
        }

        [AllowAnonymous]
        public async Task<IActionResult> ByCategory(int id)
        {
            var category =  await _categoryService.GetCategoryWithNewsAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Search(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return RedirectToAction(nameof(Index));
            }
            var results = await _newsService.SearchNewsAsync(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            return View(results);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(new NewsViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsViewModel model)
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["ErrorMessage"] = "You must be logged in to create news.";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
                return View(model);
            }

            var news = new News
            {
                Title = model.Title,
                Summary = model.Summary,
                Content = model.Content,
                ImageUrl = model.ImageUrl,
                CategoryId = model.CategoryId,
                IsFeatured = model.IsFeatured,
                PublicationDate = model.PublicationDate == default ? DateTime.Now : model.PublicationDate,
                AuthorId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            };

            await _newsService.CreateNewsAsync(news);
            TempData["SuccessMessage"] = "News article created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var news = await _newsService.GetNewsByIdAsync(id);
            if (news == null)
                return NotFound();

            var categories = await _categoryService.GetAllCategoriesAsync();

            var viewModel = new NewsViewModel
            {
                Id = news.Id,
                Title = news.Title,
                Content = news.Content,
                Summary = news.Summary,
                ImageUrl = news.ImageUrl,
                IsFeatured = news.IsFeatured,
                PublicationDate = news.PublicationDate,
                CategoryId = news.CategoryId
            };

            ViewBag.Categories = new SelectList(categories, "Id", "Name", viewModel.CategoryId);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NewsViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
                return View(model);
            }

            var existingNews = await _newsService.GetNewsByIdAsync(id);
            if (existingNews == null)
                return NotFound();

            existingNews.Title = model.Title;
            existingNews.Content = model.Content;
            existingNews.Summary = model.Summary;
            existingNews.ImageUrl = model.ImageUrl;
            existingNews.PublicationDate = model.PublicationDate;
            existingNews.IsFeatured = model.IsFeatured;
            existingNews.CategoryId = model.CategoryId;

            await _newsService.UpdateNewsAsync(existingNews);

            TempData["SuccessMessage"] = "News article updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _newsService.DeleteNewsAsync(id);
                TempData["SuccessMessage"] = "News article deleted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting news article with ID {NewsId}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the news article.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
