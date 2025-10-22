using NewsWebsite.Models;

namespace NewsWebsite.Services
{
    public interface IContactService
    {
        Task<IEnumerable<ContactMessage>> GetAllMessagesAsync();
        Task<ContactMessage> GetMessageByIdAsync(int id);
        Task<IEnumerable<ContactMessage>> GetUnreadMessagesAsync();
        Task<IEnumerable<ContactMessage>> GetRecentMessagesAsync(int count);
        Task CreateMessageAsync(ContactMessage message);
        Task UpdateMessageAsync(ContactMessage message);
        Task DeleteMessageAsync(int id);
        Task MarkMessageAsReadAsync(int messageId);
        Task MarkAllMessagesAsReadAsync();
    }
}
