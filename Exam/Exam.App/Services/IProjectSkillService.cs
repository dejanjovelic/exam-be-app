using Exam.App.Services.Dtos;

namespace Exam.App.Services
{
    public interface IProjectSkillService
    {
        Task CreateAsync(int projectId, CreateProjectSkillDto projectSkillDto, string? userId);
        Task<List<ProjectSkillDto>> GetAllAsync(int projectId);
    }
}