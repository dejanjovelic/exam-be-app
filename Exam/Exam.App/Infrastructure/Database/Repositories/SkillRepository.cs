using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Exam.App.Infrastructure.Database.Repositories
{
    public class SkillRepository : ISkillRepository
    {
        private readonly AppDbContext _context;

        public SkillRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Skill>> GetAllAsync()
        {
            return await _context.Skills
                 .ToListAsync();
        }

        public async Task<bool> SkillExist(int skillId) 
        {
            return await _context.Skills
                .AnyAsync(s => s.Id == skillId);
        }
    }
}
