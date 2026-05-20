using Exam.App.Services.Dtos;

namespace Exam.App.Domain.Repositories;

public interface IProjectRepository
{
    Task<Project> CreateAsync(Project project);
    Task<Project?> GetByIdAsync(int id);
    Task<List<Project>> GetByUserIdAsync(string userId);
    Task UpdateAsync(Project project);
    Task DeleteAsync(Project project);
    Task<List<Project>> GetAllAsync();
    Task<bool> ProjectExist(int projectId);
    Task<List<Project>> GetAllComplitedByUserIdAndFilteredAsync(string userId, UserFilterDto userFilterDto);
}