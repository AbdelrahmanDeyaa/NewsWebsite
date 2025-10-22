namespace NewsWebsite.Models
{
    public class TeamMember
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Bio { get; set; }
        public string PhotoUrl { get; set; }
        public string Email { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
