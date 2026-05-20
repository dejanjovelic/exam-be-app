using AutoMapper;
using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos;
using Exam.App.Services.Exceptions;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel;

namespace Exam.App.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProjectService(IProjectRepository projectRepository, IMapper mapper, UserManager<ApplicationUser> userManager)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task<ProjectDto> CreateAsync(ProjectDto dto, string username)
    {
        var user = await _userManager.FindByNameAsync(username);
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            StartedAt = DateTime.SpecifyKind(dto.StartedAt, DateTimeKind.Utc),
            Status = ProjectStatus.Draft,
            UserId = user.Id
        };

        var created = await _projectRepository.CreateAsync(project);
        return _mapper.Map<ProjectDto>(created);
    }

    public async Task<ProjectDto> UpdateAsync(int id, ProjectDto dto, string userId)
    {
        var project = await GetProjectOrThrowAsync(id);
        ThrowIfNotOwner(project.UserId, userId);

        project.Name = dto.Name;
        project.Description = dto.Description;
        project.StartedAt = DateTime.SpecifyKind(dto.StartedAt, DateTimeKind.Utc);

        await _projectRepository.UpdateAsync(project);
        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto> UpdateProjectStatusAsync(int id, UpdateProjectStatusDto statusDto, string userId)
    {
        Project project = await GetProjectOrThrowAsync(id);
        ThrowIfNotOwner(project.UserId, userId);

        if (statusDto.Status == ProjectStatus.Published || statusDto.Status == ProjectStatus.Draft)
        {
            project.Status = statusDto.Status;
            if (project.CompletedAt != null)
            {
                project.CompletedAt = null;
            }
        }
        else if (statusDto.Status == ProjectStatus.Completed)
        {
            project.Status = statusDto.Status;
            project.CompletedAt = DateTime.UtcNow;
        }

        await _projectRepository.UpdateAsync(project);
        return _mapper.Map<ProjectDto>(project);
    }

    public async Task DeleteAsync(int id, string userId)
    {
        Project project = await GetProjectOrThrowAsync(id);
        ThrowIfNotOwner(project.UserId, userId);
        await _projectRepository.DeleteAsync(project);
    }

    public async Task<List<ProjectDto>> GetByUserIdAsync(string userId)
    {
        var projects = await _projectRepository.GetByUserIdAsync(userId);
        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<List<ProjectDto>> GetAllComplitedByUserIdAndFilteredAsync(string userId, UserFilterDto userFilterDto) 
    {
        List<Project> projects = await _projectRepository.GetAllComplitedByUserIdAndFilteredAsync(userId, userFilterDto);
        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<List<ProjectDto>> GetOwnedAsync(string username)
    {
        var user = await _userManager.FindByNameAsync(username);
        return await GetByUserIdAsync(user.Id);
    }

    private async Task<Project> GetProjectOrThrowAsync(int id)
    {
        Project project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
        {
            throw new NotFoundException(id);
        }
        return project;
    }

    private void ThrowIfNotOwner(string userId, string ownerId)
    {
        if (userId != ownerId)
        {
            throw new ForbiddenException($"User with {userId} is not allowed to perform this action.");
        }

    }
}