using AutoMapper;
using EPICS.Server.Application.DTO.CBDGroupDTO;
using EPICS.Server.Application.DTO.DepartmentDTO;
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

            #region Department Mapping
            CreateMap<Department, GetDepartmentDTO>();

            CreateMap<GetDepartmentDTO, Department>();

            CreateMap<CreateDepartmentDTO, Department>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false));

            CreateMap<UpdateDepartmentDTO, Department>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.LastModifiedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted));
            #endregion

            #region CBDGroup

            CreateMap<CBDGroup, GetCBDGroupDTO>();

            CreateMap<GetCBDGroupDTO, CBDGroup>();

            CreateMap<CreateCBDGroupDTO, CBDGroup>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false));

            CreateMap<UpdateCBDGroupDTO, CBDGroup>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.LastModifiedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted));
            #endregion



        }
    }
}
