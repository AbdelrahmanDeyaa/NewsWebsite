using NewsWebsite.Models;

namespace NewsWebsite.Services
{
    public interface ITeamService
    {
        Task<IEnumerable<TeamMember>> GetAllTeamMembersAsync();
        Task<TeamMember> GetTeamMemberByIdAsync(int id);
        Task<IEnumerable<TeamMember>> GetActiveTeamMembersAsync();
        Task<IEnumerable<TeamMember>> GetTeamMembersByRoleAsync(string role);
        Task CreateTeamMemberAsync(TeamMember teamMember);
        Task UpdateTeamMemberAsync(TeamMember teamMember);
        Task DeleteTeamMemberAsync(int id);
    }
}
