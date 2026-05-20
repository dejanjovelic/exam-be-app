using AutoMapper;
using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos;

namespace Exam.App.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IMapper mapper, IProjectRepository projectRepository)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _projectRepository = projectRepository;
    }

    public async Task<PaginatedListDto<ProfileDto>> GetAllUsersAsync(int page, int pageSize)
    {
        var paginatedUsers = await _userRepository.GetAllAsync(page, pageSize);
        return new PaginatedListDto<ProfileDto>(paginatedUsers.Items, paginatedUsers.Page, paginatedUsers.PageSize, paginatedUsers.TotalCount);
    }

    public async Task<PaginatedListDto<ProfileDto>> GetAllComplitedAndFilteredAsync(UserFilterDto userFilterDto, int page, int pageSize)
    {
        var paginatedUsers = await _userRepository.GetAllComplitedAndFilteredAsync(userFilterDto, page, pageSize);
        return new PaginatedListDto<ProfileDto>(paginatedUsers.Items, paginatedUsers.Page, paginatedUsers.PageSize, paginatedUsers.TotalCount);
    }
}
