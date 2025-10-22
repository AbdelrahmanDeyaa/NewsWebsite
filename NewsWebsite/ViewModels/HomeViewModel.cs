using NewsWebsite.Models;

namespace NewsWebsite.ViewModels
{
    public class HomeViewModel
    {
        public IEnumerable<News> FeaturedNews { get; set; }
        public IEnumerable<News> LatestNews { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<News> TrendingNews { get; set; }
        public IEnumerable<TeamMember> TeamMembers { get; set; }

    }
}
