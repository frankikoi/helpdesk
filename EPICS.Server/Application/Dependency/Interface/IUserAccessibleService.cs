using EPICS.Server.Application.DTO.UserAccessibleDepartmentDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface IUserAccessibleService : IBaseRepository<UserAccessible>
    {
        Task<ResultResponse<List<GetUserAccessibleDTO>>> GetAllUserAccessible();

        Task<ResultResponse<List<GetUserAccessibleDTO>>> GetUserAccessibleByUserId(string userID);

        Task<ResultResponse<GetUserAccessibleDTO>> CreateUserAccessible(CreateUserAccessibleDTO userAccessibleDTO);

        Task<ResultResponse<GetUserAccessibleDTO>> UpdateUserAccessible(UpdateUserAccessibleDTO userAccessibleDTO);

        Task<ResultResponse<bool>> DeleteUserAccessibleById(int id);
    }
}
