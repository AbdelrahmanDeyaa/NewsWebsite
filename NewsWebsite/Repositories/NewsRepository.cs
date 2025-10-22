using Microsoft.EntityFrameworkCore;
using NewsWebsite.Data;
using NewsWebsite.Models;

namespace NewsWebsite.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly ApplicationDbContext _context;

        public NewsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<News> GetByIdAsync(int id)
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Author)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<IEnumerable<News>> GetAllAsync()
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Author)
                .OrderByDescending(n => n.PublicationDate)
                .ToListAsync();
        }

        public async Task AddAsync(News entity)
        {
            await _context.News.AddAsync(entity);
        }

        public void Update(News entity)
        {
            _context.News.Update(entity);
        }

        public void Delete(News entity)
        {
            _context.News.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<News>> GetFeaturedNewsAsync()
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Author)
                .Where(n => n.IsFeatured && n.PublicationDate <= DateTime.Now)
                .OrderByDescending(n => n.PublicationDate)
                .Take(5)
                .ToListAsync();
        }

        public async Task<IEnumerable<News>> GetNewsByCategoryAsync(int categoryId)
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Author)
                .Where(n => n.CategoryId == categoryId && n.PublicationDate <= DateTime.Now)
                .OrderByDescending(n => n.PublicationDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<News>> GetLatestNewsAsync(int count)
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Author)
                .Where(n => n.PublicationDate <= DateTime.Now)
                .OrderByDescending(n => n.PublicationDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<News>> SearchNewsAsync(string searchTerm)
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Author)
                .Where(n => n.PublicationDate <= DateTime.Now &&
                           (n.Title.Contains(searchTerm) ||
                            n.Content.Contains(searchTerm) ||
                            n.Summary.Contains(searchTerm)))
                .OrderByDescending(n => n.PublicationDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<News>> GetNewsWithDetailsAsync()
        {
            return await _context.News
                .Include(n => n.Category)
                .Include(n => n.Author)
                .OrderByDescending(n => n.PublicationDate)
                .ToListAsync();
        }
    }
}
