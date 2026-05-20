namespace Exam.App.Domain.Repositories
{
    public interface IProjectSkillRepository
    {
        Task CreateAsync(ProjectSkill projectSkill);
        Task<List<ProjectSkill>> GetAllAsync(int projectId);
    }
}