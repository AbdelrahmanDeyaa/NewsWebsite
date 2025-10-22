using NewsWebsite.Models;

namespace NewsWebsite.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalNews { get; set; }
        public int UnreadMessages { get; set; }
        public int TotalTeamMembers { get; set; }
        public IEnumerable<ContactMessage> RecentMessages { get; set; }
        public IEnumerable<News> RecentNews { get; set; }
    }
}
