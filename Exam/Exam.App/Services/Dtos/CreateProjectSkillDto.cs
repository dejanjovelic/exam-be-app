using Exam.App.Domain;
using System.ComponentModel.DataAnnotations;

namespace Exam.App.Services.Dtos
{
    public class CreateProjectSkillDto
    {
        [Required]
        public int ProjectId { get; set; }
        [Required]
        public int SkillId { get; set; }
        [Required]
        public string Description { get; set; }
    }
}
