using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Exam.App.Infrastructure.Database.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Project> CreateAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects.FindAsync(id);
    }

    public async Task<List<Project>> GetByUserIdAsync(string userId)
    {
        return await _context.Projects
            .Where(p => p.UserId == userId)
            .Include(p => p.Skills)
            .ThenInclude(ps => ps.Skill)
            .ToListAsync();
    }

    public async Task<List<Project>> GetAllComplitedByUserIdAndFilteredAsync(string userId, UserFilterDto userFilterDto)
    {
        IQueryable<Project> projects = _context.Projects
            .Include(p => p.Skills)
            .ThenInclude(ps => ps.Skill)
            .Where(p => p.UserId == userId &&
                p.Skills.Any(ps => p.Status == ProjectStatus.Completed));

        projects = FilterUserProjects(projects, userFilterDto);

        return await projects.ToListAsync();
    }

    public async Task UpdateAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Project project)
    {
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Project>> GetAllAsync()
    {
        return await _context.Projects
            .Include(p => p.Skills)
            .ThenInclude(s => s.Skill)
            .ToListAsync();
    }

    public async Task<bool> ProjectExist(int projectId)
    {
        return await _context.Projects
            .AnyAsync(p => p.Id == projectId);
    }

    private static IQueryable<Project> FilterUserProjects(IQueryable<Project> userProjects, UserFilterDto userFilterDto)
    {
        if (userFilterDto.SkillId != null)
        {
            userProjects = userProjects.Where(p => p.Skills.Any(ps => ps.SkillId == userFilterDto.SkillId));
        }

        return userProjects;
    }
}