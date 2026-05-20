using Exam.App.Domain;
using Exam.App.Services;
using Exam.App.Services.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Exam.App.Controllers;

[Route("api/users")]
[ApiController]
[Authorize(Roles = "User")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }
    //api/users?page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _userService.GetAllUsersAsync(page, pageSize);
        return Ok(result);
    }

    //api/users/filtered?page=1&pageSize=10
    [HttpPost("filtered")]
    public async Task<IActionResult> GetAllComplitedAndFilteredAsync([FromBody] UserFilterDto userFilterDto, [FromQuery] int page, [FromQuery] int pageSize)
    {
        var result = await _userService.GetAllComplitedAndFilteredAsync(userFilterDto, page, pageSize);
        return Ok(result);
    }
}
