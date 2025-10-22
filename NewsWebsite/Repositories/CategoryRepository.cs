using Microsoft.EntityFrameworkCore;
using NewsWebsite.Data;


using NewsWebsite.Models;

namespace NewsWebsite.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.News)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var result = await _context.Categories
                               .Include(c => c.News)
                               .ToListAsync();
            return result ?? new List<Category>();
        }

        public async Task AddAsync(Category entity)
        {
            await _context.Categories.AddAsync(entity);
        }

        public void Update(Category entity)
        {
            _context.Categories.Update(entity);
        }

        public void Delete(Category entity)
        {
            _context.Categories.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithNewsCountAsync()
        {
            return await  _context.Categories
                .Include(c => c.News)
                .Select(c => new Category
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Color = c.Color,
                    News = c.News.Where(n => n.PublicationDate <= DateTime.Now)
                    .ToList()
                })
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category> GetCategoryWithNewsAsync(int categoryId)
        {
            return await _context.Categories
                .Include(c => c.News)
                .ThenInclude(n => n.Author)
                .Where(c => c.Id == categoryId)
                .FirstOrDefaultAsync();
        }
    }
}
