using NewsWebsite.Models;
using NewsWebsite.Repositories;

namespace NewsWebsite.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contactRepository;
        private readonly ILogger<ContactService> _logger;

        public ContactService(IContactRepository contactRepository, ILogger<ContactService> logger)
        {
            _contactRepository = contactRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<ContactMessage>> GetAllMessagesAsync()
        {
            try
            {
                return await _contactRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all contact messages");
                throw;
            }
        }

        public async Task<ContactMessage> GetMessageByIdAsync(int id)
        {
            try
            {
                return await _contactRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contact message with ID {MessageId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<ContactMessage>> GetUnreadMessagesAsync()
        {
            try
            {
                return await _contactRepository.GetUnreadMessagesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving unread messages");
                throw;
            }
        }

        public async Task<IEnumerable<ContactMessage>> GetRecentMessagesAsync(int count)
        {
            try
            {
                return await _contactRepository.GetRecentMessagesAsync(count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving recent messages");
                throw;
            }
        }

        public async Task CreateMessageAsync(ContactMessage message)
        {
            try
            {
                if (message == null)
                    throw new ArgumentNullException(nameof(message));

                await _contactRepository.AddAsync(message);
                await _contactRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating contact message");
                throw;
            }
        }

        public async Task UpdateMessageAsync(ContactMessage message)
        {
            try
            {
                if (message == null)
                    throw new ArgumentNullException(nameof(message));

                _contactRepository.Update(message);
                await _contactRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating contact message with ID {MessageId}", message.Id);
                throw;
            }
        }

        public async Task DeleteMessageAsync(int id)
        {
            try
            {
                var message = await _contactRepository.GetByIdAsync(id);
                if (message != null)
                {
                    _contactRepository.Delete(message);
                    await _contactRepository.SaveAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting contact message with ID {MessageId}", id);
                throw;
            }
        }

        public async Task MarkMessageAsReadAsync(int messageId)
        {
            try
            {
                await _contactRepository.MarkAsReadAsync(messageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking message as read with ID {MessageId}", messageId);
                throw;
            }
        }

        public async Task MarkAllMessagesAsReadAsync()
        {
            try
            {
                await _contactRepository.MarkAllAsReadAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking all messages as read");
                throw;
            }
        }
    }
}
