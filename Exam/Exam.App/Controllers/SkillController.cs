using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Exam.App.Services.Dtos;
using Exam.App.Services;

namespace Exam.App.Controllers
{
    [Route("api/skills")]
    [ApiController]
    [Authorize(Roles ="User")]
    public class SkillController : ControllerBase
    {
        private readonly ISkillService _skillService;

        public SkillController(ISkillService skillService) 
        { 
            _skillService = skillService;
        }

        //api/skills
        [HttpGet]
        public async Task<ActionResult<List<SkillsDto>>> GetAllAsync() 
        {
            List<SkillsDto> skills = await _skillService.GetAllAsync();
            return Ok(skills);
        }
    }
}
