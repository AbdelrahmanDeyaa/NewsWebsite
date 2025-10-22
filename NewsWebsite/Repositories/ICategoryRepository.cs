using NewsWebsite.Models;

namespace NewsWebsite.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetCategoriesWithNewsCountAsync();
        Task<Category> GetCategoryWithNewsAsync(int categoryId);
    }
}
