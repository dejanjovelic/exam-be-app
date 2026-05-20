using Exam.App.Services;
using Exam.App.Services.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Security.Claims;

namespace Exam.App.Controllers
{
    [Route("api/projects/{projectId}/skills")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class ProjectSkillController : ControllerBase
    {
        private readonly IProjectSkillService _skillService;

        public ProjectSkillController(IProjectSkillService skillService)
        {
            _skillService = skillService;
        }

        //api/projects/1/skills
        [HttpGet]
        public async Task<ActionResult<List<ProjectSkillDto>>> GetAllAsync([FromRoute] int projectId)
        {
            return Ok(await _skillService.GetAllAsync(projectId));
        }

        //api/projects/1/skills
        [HttpPost]
        public async Task<ActionResult> CreateAsync([FromRoute] int projectId, [FromBody] CreateProjectSkillDto projectSkillDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string userId = User.FindFirstValue("id");
            await _skillService.CreateAsync(projectId, projectSkillDto, userId);
            return NoContent();
        }
    }
}
