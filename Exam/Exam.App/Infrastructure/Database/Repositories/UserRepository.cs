using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Exam.App.Infrastructure.Database.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<ProfileDto>> GetAllAsync(int page, int pageSize)
    {
        var totalCount = await _context.Users.CountAsync();

        var query = from u in _context.Users
                    .Where(u => !_context.UserRoles
                    .Any(r => r.UserId == u.Id &&
                    r.RoleId == "b1c4c3f8-4d2f-4e62-9a4b-8e3a2a9e8a01"))
                    join p in _context.Projects on u.Id equals p.UserId into userProjects
                    select new ProfileDto
                    {
                        Id = u.Id,
                        Username = u.UserName,
                        Email = u.Email,
                        Name = u.Name,
                        Surname = u.Surname,
                        ComplitedProjectsCount = userProjects.Count(p => p.Status == ProjectStatus.Completed),
                        PublishedProjectsCount = userProjects.Count(p => p.Status == ProjectStatus.Published),
                        LastComplitedProjectDate = userProjects.Where(p => p.UserId == u.Id && p.Status == ProjectStatus.Completed).Max(p => p.CompletedAt)
                    };


        var items = await query
            .OrderByDescending(p => p.ComplitedProjectsCount)
            .ThenByDescending(p => p.PublishedProjectsCount)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<ProfileDto>(items, page, pageSize, totalCount);
    }

    public async Task<PaginatedList<ProfileDto>> GetAllComplitedAndFilteredAsync(UserFilterDto userFilterDto, int page, int pageSize)
    {
        IQueryable<ApplicationUser> users = _context.Users
            .Where(u => !_context.UserRoles.Any(ur =>
            u.Id == ur.UserId &&
            ur.RoleId == "b1c4c3f8-4d2f-4e62-9a4b-8e3a2a9e8a01"));

        IQueryable<Project> projects = _context.Projects;

        if (userFilterDto != null)
        {
            projects = projects
                .Where(p => p.Status==ProjectStatus.Completed && 
                p.Skills.Any(ps => ps.SkillId == userFilterDto.SkillId));

            users = users
                .Where(u => projects
                .Any(p => p.UserId == u.Id));
        }

        IQueryable<ProfileDto> profileDtos = users.Select(u =>
        new ProfileDto
        {
            Id = u.Id,
            Username = u.UserName,
            Email = u.Email,
            Name = u.Name,
            Surname = u.Surname,
            ComplitedProjectsCount = projects.Count(p => p.Status == ProjectStatus.Completed && p.UserId == u.Id),
            PublishedProjectsCount = projects.Count(p => p.Status == ProjectStatus.Published && p.UserId == u.Id),
            LastComplitedProjectDate = projects.Where(p => p.UserId == u.Id && p.Status == ProjectStatus.Completed).Max(p => p.CompletedAt)
        }
        );

        List<ProfileDto> items = await profileDtos
            .OrderByDescending(p => p.ComplitedProjectsCount)
            .ThenByDescending(p => p.PublishedProjectsCount)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var totalCount = await users.CountAsync();

        return new PaginatedList<ProfileDto>(items, page, pageSize, totalCount);

    }

}