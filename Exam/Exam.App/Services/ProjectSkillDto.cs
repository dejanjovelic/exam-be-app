using Exam.App.Domain;

namespace Exam.App.Services
{
    public class ProjectSkillDto
    {
        public int ProjectId { get; set; }
        public int SkillId { get; set; }
        public Skill? Skill { get; set; }
        public string Description { get; set; }
    }
}
