using Exam.App.Services.Dtos;

namespace Exam.App.Services;

public interface IProjectService
{
    Task<ProjectDto> CreateAsync(ProjectDto dto, string username);
    Task<ProjectDto> UpdateAsync(int id, ProjectDto dto, string userId);
    Task<ProjectDto> UpdateProjectStatusAsync(int id, UpdateProjectStatusDto statusDto, string userId);
    Task DeleteAsync(int id, string userId);
    Task<List<ProjectDto>> GetByUserIdAsync(string userId);
    Task<List<ProjectDto>> GetOwnedAsync(string username);
    Task<List<ProjectDto>> GetAllComplitedByUserIdAndFilteredAsync(string userId, UserFilterDto userFilterDto);
}
