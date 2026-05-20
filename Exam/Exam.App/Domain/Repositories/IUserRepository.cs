using Exam.App.Services.Dtos;

namespace Exam.App.Domain.Repositories;

public interface IUserRepository
{
    Task<PaginatedList<ProfileDto>> GetAllAsync( int page, int pageSize);
    Task<PaginatedList<ProfileDto>> GetAllComplitedAndFilteredAsync(UserFilterDto userFilterDto, int page, int pageSize);
}
