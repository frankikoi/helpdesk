using AutoMapper;
using EPICS.Server.Application.DTO.CBDGroupDTO;
using EPICS.Server.Application.DTO.CurrencyDTO;
using EPICS.Server.Application.DTO.CustomerDTO;
using EPICS.Server.Application.DTO.DepartmentDTO;
using EPICS.Server.Application.DTO.GeneralSettingDTO;
using EPICS.Server.Application.DTO.UserAccessibleDepartmentDTO;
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

            #region Currency Mapping

            CreateMap<Currency, GetCurrencyDTO>();

            CreateMap<GetCurrencyDTO, Currency>();

            CreateMap<CreateCurrencyDTO, Currency>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false));

            CreateMap<UpdateCurrencyDTO, Currency>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.LastModifiedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted));

            #endregion

            #region UserAccessibleDepartment Mapping

            CreateMap<UserAccessible, GetUserAccessibleDTO>();

            CreateMap<GetUserAccessibleDTO, UserAccessible>();

            CreateMap<CreateUserAccessibleDTO, UserAccessible>()
                .ForMember(dest => dest.HasAccess, opt => opt.MapFrom(src => true));

            CreateMap<UpdateUserAccessibleDTO, UserAccessible>()
                .ForMember(dest => dest.HasAccess, opt => opt.MapFrom(src => src.HasAccess));
            #endregion

            #region GeneralSetting Mapping
            CreateMap<GeneralSetting, GetGeneralSettingDTO>();

            CreateMap<GetGeneralSettingDTO, GeneralSetting>();

            CreateMap<CreateGeneralSettingDTO, GeneralSetting>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdateGeneralSettingDTO, GeneralSetting>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.LastModifiedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now));
            #endregion

            #region Customer Mapping

            CreateMap<Customer, GetCustomerDTO>();

            CreateMap<GetCustomerDTO, Customer>();

            CreateMap<CreateCustomerDTO, Customer>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false));

            CreateMap<UpdateCustomerDTO, Customer>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedBy, opt => opt.MapFrom(src => src.LastModifiedBy))
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted));
            #endregion
        }
    }
}
