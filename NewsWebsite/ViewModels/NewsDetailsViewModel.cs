using NewsWebsite.Models;

namespace NewsWebsite.ViewModels
{
    public class NewsDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Summary { get; set; }
        public string ImageUrl { get; set; }
        public DateTime PublicationDate { get; set; }
        public string CategoryName { get; set; }
        public string CategoryColor { get; set; }
        public string AuthorName { get; set; }
        public string AuthorProfilePicture { get; set; }
        public IEnumerable<News> RelatedNews { get; set; }
    }
}
