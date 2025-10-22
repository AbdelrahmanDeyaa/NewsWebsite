using Microsoft.EntityFrameworkCore;
using NewsWebsite.Data;
using NewsWebsite.Models;
using NewsWebsite.Repositories;

namespace NewsWebsite.Services
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _newsRepository;
        private readonly ILogger<NewsService> _logger;
        private readonly ApplicationDbContext _context;


        public NewsService(INewsRepository newsRepository, ILogger<NewsService> logger, ApplicationDbContext context)
        {
            _newsRepository = newsRepository;
            _logger = logger;
            _context = context;
        }

        public async Task<News> GetNewsByIdAsync(int id)
        {
            try
            {
                return await _newsRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving news with ID {NewsId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<News>> GetRelatedNewsAsync(int newsId)
        {
            var news = await _context.News
                .Include(n => n.Category)
                .FirstOrDefaultAsync(n => n.Id == newsId);

            if (news == null)
                return new List<News>();

            var relatedNews = await _context.News
                .Where(n => n.CategoryId == news.CategoryId && n.Id != newsId)
                .OrderByDescending(n => n.PublicationDate)
                .Take(5)
                .ToListAsync();

            return relatedNews;
        }

        public async Task<IEnumerable<News>> GetFeaturedNewsAsync()
        {
            try
            {
                return await _newsRepository.GetFeaturedNewsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving featured news");
                throw;
            }
        }

        public async Task<IEnumerable<News>> GetNewsByCategoryAsync(int categoryId)
        {
            try
            {
                return await _newsRepository.GetNewsByCategoryAsync(categoryId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving news for category {CategoryId}", categoryId);
                throw;
            }
        }

        public async Task<IEnumerable<News>> GetLatestNewsAsync(int count)
        {
            try
            {
                return await _newsRepository.GetLatestNewsAsync(count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving latest {Count} news", count);
                throw;
            }
        }

        public async Task CreateNewsAsync(News news)
        {
            if (news == null)
                throw new ArgumentNullException(nameof(news));

            await _newsRepository.AddAsync(news);
            await _newsRepository.SaveAsync();
        }

        public async Task UpdateNewsAsync(News news)
        {
            try
            {
                if (news == null)
                    throw new ArgumentNullException(nameof(news));

                _newsRepository.Update(news);
                await _newsRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating news with ID {NewsId}", news.Id);
                throw;
            }
        }

        public async Task DeleteNewsAsync(int id)
        {
            try
            {
                var news = await _newsRepository.GetByIdAsync(id);
                if (news != null)
                {
                    _newsRepository.Delete(news);
                    await _newsRepository.SaveAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting news with ID {NewsId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<News>> SearchNewsAsync(string searchTerm)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Category)
                .Where(n =>
                    n.Title.Contains(searchTerm) ||
                    n.Summary.Contains(searchTerm))
                .OrderByDescending(n => n.PublicationDate)
                .ToListAsync();
        }


        public async Task<IEnumerable<News>> GetAllNewsAsync()
        {
            try
            {
                return await _newsRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all news");
                throw;
            }
        }
    }
}
