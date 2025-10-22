using NewsWebsite.Models;

namespace NewsWebsite.Repositories
{
    public interface ITeamRepository :IRepository<TeamMember>
    {
        Task<IEnumerable<TeamMember>> GetActiveTeamMembersAsync();
        Task<IEnumerable<TeamMember>> GetTeamMembersByRoleAsync(string role);
    }
}
