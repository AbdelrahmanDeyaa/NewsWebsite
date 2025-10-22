using Microsoft.EntityFrameworkCore;
using NewsWebsite.Data;
using NewsWebsite.Models;

namespace NewsWebsite.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly ApplicationDbContext _context;

        public ContactRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ContactMessage> GetByIdAsync(int id)
        {
            return await _context.ContactMessages
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<ContactMessage>> GetAllAsync()
        {
            return await _context.ContactMessages
                .OrderByDescending(c => c.SubmittedAt)
                .ToListAsync();
        }

        public async Task AddAsync(ContactMessage entity)
        {
            await _context.ContactMessages.AddAsync(entity);
        }

        public void Update(ContactMessage entity)
        {
            _context.ContactMessages.Update(entity);
        }

        public void Delete(ContactMessage entity)
        {
            _context.ContactMessages.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ContactMessage>> GetUnreadMessagesAsync()
        {
            return await _context.ContactMessages
                .Where(c => !c.IsRead)
                .OrderByDescending(c => c.SubmittedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ContactMessage>> GetRecentMessagesAsync(int count)
        {
            return await _context.ContactMessages
                .OrderByDescending(c => c.SubmittedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task MarkAsReadAsync(int messageId)
        {
            var message = await _context.ContactMessages.FindAsync(messageId);
            if (message != null)
            {
                message.IsRead = true;
                _context.ContactMessages.Update(message);
                await SaveAsync();
            }
        }

        public async Task MarkAllAsReadAsync()
        {
            var unreadMessages = await GetUnreadMessagesAsync();
            foreach (var message in unreadMessages)
            {
                message.IsRead = true;
            }
            await SaveAsync();
        }
    }
}
