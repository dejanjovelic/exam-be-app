using Exam.App.Domain;

namespace Exam.App.Domain.Repositories
{
    public interface ISkillRepository
    {
        Task<List<Skill>> GetAllAsync();
        Task<bool> SkillExist(int skillId);
    }
}