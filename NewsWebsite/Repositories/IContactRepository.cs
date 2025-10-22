using NewsWebsite.Models;

namespace NewsWebsite.Repositories
{
    public interface IContactRepository : IRepository<ContactMessage>
    {
        Task<IEnumerable<ContactMessage>> GetUnreadMessagesAsync();
        Task<IEnumerable<ContactMessage>> GetRecentMessagesAsync(int count);
        Task MarkAsReadAsync(int messageId);
        Task MarkAllAsReadAsync();
    }
}
