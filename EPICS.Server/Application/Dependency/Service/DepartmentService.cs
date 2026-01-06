using AutoMapper;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.DepartmentDTO;
using EPICS.Server.Application.DTO.UserTypeDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EPICS.Server.Application.Dependency.Service
{
    public class DepartmentService : BaseRepository<Department>, IDepartmentService
    {
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public DepartmentService(EPicsDbContext context, IMapper mapper, ICurrentUserService currentUserService) : base(context)
        {
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<ResultResponse<List<GetDepartmentDTO>>> GetAllDepartment()
        {
            try
            {
                var departments = await GetAllAsync();
                if (departments == null || departments.Count < 1)
                    return ResponseHelper.BuildFailure<List<GetDepartmentDTO>>("No Departments found");

                var departmentsDTO = _mapper.Map<List<GetDepartmentDTO>>(departments);

                return ResponseHelper.BuildSuccess("Departments retrieved successfully.", departmentsDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<List<GetDepartmentDTO>>($"An error occurred while retrieving Department: {ex.Message}");

            }
        }

        public async Task<ResultResponse<GetDepartmentDTO>> GetDepartmentById(int departmentId)
        {
            try
            {
                var department = await GetByIntIdAsync(departmentId);
                if (department == null)
                    return ResponseHelper.BuildFailure<GetDepartmentDTO>($"Department Id: {departmentId} not found.");

                var departmentDTO = _mapper.Map<GetDepartmentDTO>(department);

                return ResponseHelper.BuildSuccess($"Department Id: {departmentDTO.DepartmentId} retrieved successfully.", departmentDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<GetDepartmentDTO>($"An error occurred while retrieving Department Id: {departmentId}: {ex.Message}");
            }
        }

       
        public async Task<ResultResponse<GetDepartmentDTO>> CreateDepartment(CreateDepartmentDTO departmentDTO)
        {

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                departmentDTO.CreatedBy = _currentUserService.GetEmail();
                var department = _mapper.Map<Department>(departmentDTO);
                await SaveAsync(department);

                var savedEntity = _mapper.Map<GetDepartmentDTO>(department);

                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess("Department created successfully.", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetDepartmentDTO>($"An error occurred while creating Department: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetDepartmentDTO>> UpdateDepartment(UpdateDepartmentDTO departmentDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                departmentDTO.LastModifiedBy = _currentUserService.GetEmail();
                var department = await GetByIntIdAsync(departmentDTO.DepartmentId);
                if (department == null)
                {
                    return ResponseHelper.BuildFailure<GetDepartmentDTO>(
                        $"Department with Id {departmentDTO.DepartmentId} not found.");
                }

                _mapper.Map(departmentDTO, department);

                await SaveAsync(department);

                var savedEntity = _mapper.Map<GetDepartmentDTO>(department);

                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess("Department updated successfully.", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetDepartmentDTO>($"An error occurred while updating Department: {ex.Message}");
            }
        }

        public async Task<ResultResponse<bool>> DeleteDepartmentById(int departmentId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingDepartment = await GetByIntIdAsync(departmentId);
                if (existingDepartment == null)
                    return ResponseHelper.BuildFailure<bool>($"Department id: {departmentId} not found for deletion.");

                Delete(existingDepartment);
                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess($"Department {departmentId} deleted successfully.", true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<bool>($"An error occurred while deleting department id {departmentId}: {ex.Message}");
            }
        }

        public async Task<ResultResponse<string>> ValidateForCreate(CreateDepartmentDTO departmentDTO)
        {
            if (string.IsNullOrWhiteSpace(departmentDTO.DepartmentName))
                return ResponseHelper.BuildFailure<string>("Department name is required.");

            if (string.IsNullOrWhiteSpace(departmentDTO.Remarks))
                return ResponseHelper.BuildFailure<string>("Remarks are required.");

            var exists = await _context.tbl_Departments
                .AnyAsync(d => d.DepartmentName == departmentDTO.DepartmentName && !d.IsDeleted);

            if (exists)
                return ResponseHelper.BuildFailure<string>("Department name already exists.");

            return ResponseHelper.BuildSuccess("Valid Department", "Valid Department");
        }

        public async Task<ResultResponse<string>> ValidateForUpdate(UpdateDepartmentDTO departmentDTO)
        {
            if (departmentDTO.DepartmentId <= 0)
                return ResponseHelper.BuildFailure<string>("Invalid Department Id.");

            var department = await _context.tbl_Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == departmentDTO.DepartmentId && !d.IsDeleted);

            if (department == null)
                return ResponseHelper.BuildFailure<string>("Department does not exist.");

            if (string.IsNullOrWhiteSpace(departmentDTO.DepartmentName))
                return ResponseHelper.BuildFailure<string>("Department name is required.");

            if (string.IsNullOrWhiteSpace(departmentDTO.Remarks))
                return ResponseHelper.BuildFailure<string>("Remarks are required.");

            var exists = await _context.tbl_Departments
                .AnyAsync(d => d.DepartmentName == departmentDTO.DepartmentName
                               && d.DepartmentId != departmentDTO.DepartmentId
                               && !d.IsDeleted);

            if (exists)
                return ResponseHelper.BuildFailure<string>("Another department with the same name already exists.");

            return ResponseHelper.BuildSuccess("Valid Department update", "Valid Department update");
        }


    }
}
