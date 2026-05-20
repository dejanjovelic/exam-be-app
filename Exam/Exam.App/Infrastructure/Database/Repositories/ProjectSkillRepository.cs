using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Exam.App.Infrastructure.Database.Repositories
{
    public class ProjectSkillRepository : IProjectSkillRepository
    {
        private readonly AppDbContext _context;

        public ProjectSkillRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectSkill>> GetAllAsync(int projectId)
        {
            return await _context.ProjectSkills
                .Where(ps => ps.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task CreateAsync(ProjectSkill projectSkill)
        {
            _context.ProjectSkills.Add(projectSkill);
            await _context.SaveChangesAsync();
        }


    }
}
