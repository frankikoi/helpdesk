using EPICS.Server.Application.DTO.GeneralSettingDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface IGeneralSettingService : IBaseRepository<GeneralSetting>
    {

        Task<ResultResponse<GetGeneralSettingDTO>> GetGeneralSetting();

        Task<ResultResponse<GetGeneralSettingDTO>> CreateGeneralSetting(CreateGeneralSettingDTO generalSettingDTO);

        Task<ResultResponse<GetGeneralSettingDTO>> UpdateGeneralSetting(UpdateGeneralSettingDTO generalSettingDTO);

        Task<ResultResponse<bool>> DeleteGeneralSetting(int id);

    }
}
