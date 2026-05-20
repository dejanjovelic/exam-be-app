using System.Security.Claims;
using Exam.App.Services;
using Exam.App.Services.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Exam.App.Controllers;

[Route("api/projects")]
[ApiController]
[Authorize(Roles = "User")]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProjectDto dto)
    {
        var username = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _projectService.CreateAsync(dto, username);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProjectDto dto)
    {
        string userId = User.FindFirstValue("id");
        var result = await _projectService.UpdateAsync(id, dto, userId);
        return Ok(result);
    }


    [HttpPut("{id}/update-project-status")]
    public async Task<IActionResult> UpdateProjectStatus(int id, UpdateProjectStatusDto statusDto)
    {
        string userId = User.FindFirstValue("id");
        var result = await _projectService.UpdateProjectStatusAsync(id, statusDto, userId);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        string userId = User.FindFirstValue("id");
        await _projectService.DeleteAsync(id, userId);
        return Ok();
    }

    [HttpGet("users/{userId}")]
    public async Task<IActionResult> GetByUser(string userId)
    {
        var result = await _projectService.GetByUserIdAsync(userId);
        return Ok(result);
    }

    //POST api/projects/users/1/filtered
    [HttpPost("users/{userId}/filtered")]
    public async Task<IActionResult> GetAllComplitedByUserAndFiltered(string userId, UserFilterDto userFilterDto) 
    {
        var result = await _projectService.GetAllComplitedByUserIdAndFilteredAsync(userId, userFilterDto);
        return Ok(result);
    }
    

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var username = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _projectService.GetOwnedAsync(username);
        return Ok(result);
    }
}
