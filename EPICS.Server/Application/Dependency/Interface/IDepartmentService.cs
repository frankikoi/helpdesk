using EPICS.Server.Application.DTO.DepartmentDTO;
using EPICS.Server.Application.DTO.UserTypeDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface IDepartmentService : IBaseRepository<Department>
    {
        Task<ResultResponse<List<GetDepartmentDTO>>> GetAllDepartment();

        Task<ResultResponse<GetDepartmentDTO>> GetDepartmentById(int departmentId);

        Task<ResultResponse<GetDepartmentDTO>> CreateDepartment(CreateDepartmentDTO departmentDTO);

        Task<ResultResponse<GetDepartmentDTO>> UpdateDepartment(UpdateDepartmentDTO departmentDTO);

        Task<ResultResponse<bool>> DeleteDepartmentById(int departmentId);

        Task<ResultResponse<string>> ValidateForCreate(CreateDepartmentDTO departmentDTO);

        Task<ResultResponse<string>> ValidateForUpdate(UpdateDepartmentDTO departmentDTO);

    }
}
