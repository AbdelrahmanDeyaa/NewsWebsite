using Microsoft.EntityFrameworkCore;
using NewsWebsite.Data;
using NewsWebsite.Models;

namespace NewsWebsite.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly ApplicationDbContext _context;

        public TeamRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TeamMember> GetByIdAsync(int id)
        {
            return await _context.TeamMembers
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TeamMember>> GetAllAsync()
        {
            return await _context.TeamMembers
                .OrderBy(t => t.DisplayOrder)
                .ToListAsync();
        }

        public async Task AddAsync(TeamMember entity)
        {
            await _context.TeamMembers.AddAsync(entity);
        }

        public void Update(TeamMember entity)
        {
            _context.TeamMembers.Update(entity);
        }

        public void Delete(TeamMember entity)
        {
            _context.TeamMembers.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TeamMember>> GetActiveTeamMembersAsync()
        {
            return await _context.TeamMembers
                .Where(t => t.IsActive)
                .OrderBy(t => t.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<TeamMember>> GetTeamMembersByRoleAsync(string role)
        {
            return await _context.TeamMembers
                .Where(t => t.Role == role && t.IsActive)
                .OrderBy(t => t.DisplayOrder)
                .ToListAsync();
        }
    }
}
