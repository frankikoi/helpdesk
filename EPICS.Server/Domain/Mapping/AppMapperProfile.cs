using AutoMapper;
using EPICS.Server.Application.DTO.UserTypeDTO;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Domain.Mapping
{
    public class AppMapperProfile : Profile
    {
        public AppMapperProfile()
        {
            #region UserType Mapping
            CreateMap<UserType, GetUserTypeDTO>();

            CreateMap<GetUserTypeDTO, UserType>();

            CreateMap<SaveUserTypeDTO, UserType>();
            #endregion


        }
    }
}
