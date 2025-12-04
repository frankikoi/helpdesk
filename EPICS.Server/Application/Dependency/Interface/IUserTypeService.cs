using EPICS.Server.Application.DTO.UserTypeDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface IUserTypeService : IBaseRepository<UserType>
    {
        Task<ResultResponse<List<GetUserTypeDTO>>> GetAllUserType();

        Task<ResultResponse<GetUserTypeDTO>> GetUserTypeById(int id);

        Task<ResultResponse<GetUserTypeDTO>> SaveUserType(SaveUserTypeDTO userType);

        Task<ResultResponse<bool>> DeleteUserTypeById(int id);

    }
}
