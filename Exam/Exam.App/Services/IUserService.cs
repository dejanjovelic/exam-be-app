using Exam.App.Services.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Exam.App.Services;

public interface IUserService
{
    Task<PaginatedListDto<ProfileDto>> GetAllUsersAsync(int page, int pageSize);
    Task<PaginatedListDto<ProfileDto>> GetAllComplitedAndFilteredAsync(UserFilterDto userFilterDto, int page, int pageSize);
}
