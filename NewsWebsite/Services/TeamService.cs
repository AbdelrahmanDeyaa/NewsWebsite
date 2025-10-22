using NewsWebsite.Models;
using NewsWebsite.Repositories;

namespace NewsWebsite.Services
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository _teamRepository;
        private readonly ILogger<TeamService> _logger;

        public TeamService(ITeamRepository teamRepository, ILogger<TeamService> logger)
        {
            _teamRepository = teamRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<TeamMember>> GetAllTeamMembersAsync()
        {
            try
            {
                return await _teamRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all team members");
                throw;
            }
        }

        public async Task<TeamMember> GetTeamMemberByIdAsync(int id)
        {
            try
            {
                return await _teamRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving team member with ID {TeamMemberId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<TeamMember>> GetActiveTeamMembersAsync()
        {
            try
            {
                return await _teamRepository.GetActiveTeamMembersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active team members");
                throw;
            }
        }

        public async Task<IEnumerable<TeamMember>> GetTeamMembersByRoleAsync(string role)
        {
            try
            {
                return await _teamRepository.GetTeamMembersByRoleAsync(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving team members by role {Role}", role);
                throw;
            }
        }

        public async Task CreateTeamMemberAsync(TeamMember teamMember)
        {
            try
            {
                if (teamMember == null)
                    throw new ArgumentNullException(nameof(teamMember));

                await _teamRepository.AddAsync(teamMember);
                await _teamRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating team member");
                throw;
            }
        }

        public async Task UpdateTeamMemberAsync(TeamMember teamMember)
        {
            try
            {
                if (teamMember == null)
                    throw new ArgumentNullException(nameof(teamMember));

                _teamRepository.Update(teamMember);
                await _teamRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating team member with ID {TeamMemberId}", teamMember.Id);
                throw;
            }
        }

        public async Task DeleteTeamMemberAsync(int id)
        {
            try
            {
                var teamMember = await _teamRepository.GetByIdAsync(id);
                if (teamMember != null)
                {
                    _teamRepository.Delete(teamMember);
                    await _teamRepository.SaveAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting team member with ID {TeamMemberId}", id);
                throw;
            }
        }
    }
}
