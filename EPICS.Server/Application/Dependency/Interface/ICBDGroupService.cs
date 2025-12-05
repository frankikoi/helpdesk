using EPICS.Server.Application.DTO.CBDGroupDTO;
using EPICS.Server.Application.DTO.UserTypeDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface ICBDGroupService : IBaseRepository<CBDGroup>
    {
        Task<ResultResponse<List<GetCBDGroupDTO>>> GetAllCBDGroup();

        Task<ResultResponse<GetCBDGroupDTO>> GetCBDGroupById(long cbdGroupId);

        Task<ResultResponse<GetCBDGroupDTO>> CreateCBDGroup(CreateCBDGroupDTO cbdGroupDTO);

        Task<ResultResponse<GetCBDGroupDTO>> UpdateCBDGroup(UpdateCBDGroupDTO cbdGroupDTO);

        Task<ResultResponse<bool>> DeleteCBDGroupById(long cbdGroupId);
    }
}
