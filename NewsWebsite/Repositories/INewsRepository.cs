using NewsWebsite.Models;

namespace NewsWebsite.Repositories
{
    public interface INewsRepository : IRepository<News>
    {
        Task<IEnumerable<News>> GetFeaturedNewsAsync();
        Task<IEnumerable<News>> GetNewsByCategoryAsync(int categoryId);
        Task<IEnumerable<News>> GetLatestNewsAsync(int count);
        Task<IEnumerable<News>> SearchNewsAsync(string searchTerm);
        Task<IEnumerable<News>> GetNewsWithDetailsAsync();
    }
}
