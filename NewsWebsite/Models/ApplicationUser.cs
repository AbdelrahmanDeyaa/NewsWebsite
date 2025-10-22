using Microsoft.AspNetCore.Identity;

namespace NewsWebsite.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
        public string Bio { get; set; }
        public DateTime JoinDate { get; set; }

        public ICollection<News> AuthoredNews { get; set; }
    }
}
