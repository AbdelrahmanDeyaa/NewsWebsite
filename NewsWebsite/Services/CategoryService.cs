using NewsWebsite.Models;
using NewsWebsite.Repositories;

namespace NewsWebsite.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            try
            {
                var categories = await _categoryRepository.GetAllAsync();
                return categories ?? new List<Category>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all categories");
                throw;
            }
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            try
            {
                return await _categoryRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving category with ID {CategoryId}", id);
                throw;
            }
        }

        public async Task<Category> GetCategoryWithNewsAsync(int id)
        {
            try
            {
                return await _categoryRepository.GetCategoryWithNewsAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving category with news for ID {CategoryId}", id);
                throw;
            }
        }

        public async Task CreateCategoryAsync(Category category)
        {
            try
            {
                if (category == null)
                    throw new ArgumentNullException(nameof(category));

                await _categoryRepository.AddAsync(category);
                await _categoryRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                throw;
            }
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            try
            {
                if (category == null)
                    throw new ArgumentNullException(nameof(category));

                _categoryRepository.Update(category);
                await _categoryRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category with ID {CategoryId}", category.Id);
                throw;
            }
        }

        public async Task DeleteCategoryAsync(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category != null)
                {
                    _categoryRepository.Delete(category);
                    await _categoryRepository.SaveAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category with ID {CategoryId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithNewsCountAsync()
        {
            try
            {
                return await _categoryRepository.GetCategoriesWithNewsCountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving categories with news count");
                throw;
            }
        }
    }
}
