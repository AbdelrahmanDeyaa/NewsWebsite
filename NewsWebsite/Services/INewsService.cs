using NewsWebsite.Models;
using System.Threading.Tasks;

namespace NewsWebsite.Services
{
    public interface INewsService
    {
        Task<News> GetNewsByIdAsync(int id);
        Task<IEnumerable<News>> GetRelatedNewsAsync(int newsId);
        Task<IEnumerable<News>> GetAllNewsAsync();
        Task<IEnumerable<News>> GetFeaturedNewsAsync();
        Task<IEnumerable<News>> GetNewsByCategoryAsync(int categoryId);
        Task<IEnumerable<News>> GetLatestNewsAsync(int count);
        Task<IEnumerable<News>> SearchNewsAsync(string searchTerm);
        Task CreateNewsAsync(News news);
        Task UpdateNewsAsync(News news);
        Task DeleteNewsAsync(int id);
    }
}
