using AutoMapper;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.CBDGroupDTO;
using EPICS.Server.Application.DTO.DepartmentDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Service
{
    public class CBDGroupService : BaseRepository<CBDGroup>, ICBDGroupService
    {
        private readonly IMapper _mapper;
        public CBDGroupService(EPicsDbContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }

        public async Task<ResultResponse<List<GetCBDGroupDTO>>> GetAllCBDGroup()
        {
            try
            {
                var cbdGroups = await GetAllAsync();
                if (cbdGroups == null || cbdGroups.Count == 0)
                    return ResponseHelper.BuildFailure<List<GetCBDGroupDTO>>("No CBD Groups found");

                var cbdGroupsDTO = _mapper.Map<List<GetCBDGroupDTO>>(cbdGroups);

                return ResponseHelper.BuildSuccess("CBD Groups retrieved successfully.", cbdGroupsDTO);
            }
            catch (Exception ex) 
            {
                return ResponseHelper.BuildFailure<List<GetCBDGroupDTO>>($"An error occurred while retrieving CBD Groups: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetCBDGroupDTO>> GetCBDGroupById(long cbdGroupId)
        {
            try
            {
                var cbdGroup = await GetByLongIdAsync(cbdGroupId);
                if (cbdGroup == null)
                    return ResponseHelper.BuildFailure<GetCBDGroupDTO>($"CBD Group Id: {cbdGroupId} not found.");

                var cbdGroupDTO = _mapper.Map<GetCBDGroupDTO>(cbdGroup);

                return ResponseHelper.BuildSuccess($"CBD Group Id: {cbdGroupDTO.CBDGroupId} retrieved successfully", cbdGroupDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<GetCBDGroupDTO>($"An error occurred while retrieving CBD Group Id: {cbdGroupId}: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetCBDGroupDTO>> CreateCBDGroup(CreateCBDGroupDTO cbdGroupDTO)
        {

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Map DTO to entity
                var cbdGroup = _mapper.Map<CBDGroup>(cbdGroupDTO);

                // Save entity
                await SaveAsync(cbdGroup);

                // Map back to DTO for response
                var savedEntity = _mapper.Map<GetCBDGroupDTO>(cbdGroup);

                // Commit transaction
                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess("CBD Group created successfully.", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetCBDGroupDTO>(
                    $"An error occurred while creating CBD Group: {ex.Message}");
            }
        }


        public async Task<ResultResponse<GetCBDGroupDTO>> UpdateCBDGroup(UpdateCBDGroupDTO cbdGroupDTO)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Find existing entity
                var cbdGroup = await GetByLongIdAsync(cbdGroupDTO.CBDGroupId);
                if (cbdGroup == null)
                {
                    return ResponseHelper.BuildFailure<GetCBDGroupDTO>(
                        $"CBD Group with Id {cbdGroupDTO.CBDGroupId} not found.");
                }

                // Map updated fields
                _mapper.Map(cbdGroupDTO, cbdGroup);

                // Save changes
                await SaveAsync(cbdGroup);

                // Map back to DTO for response
                var savedEntity = _mapper.Map<GetCBDGroupDTO>(cbdGroup);

                // Commit transaction
                await transaction.CommitAsync();

       

                return ResponseHelper.BuildSuccess("CBD Group updated successfully.", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetCBDGroupDTO>(
                    $"An error occurred while updating CBD Group: {ex.Message}");
            }
        }


        public async Task<ResultResponse<bool>> DeleteCBDGroupById(long cbdGroupId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingCBDGroup = await GetByLongIdAsync(cbdGroupId);
                if (existingCBDGroup == null)
                    return ResponseHelper.BuildFailure<bool>($"CBD Group Id: {cbdGroupId} not found for deletion");

                Delete(existingCBDGroup);
                await transaction.CommitAsync();
                return ResponseHelper.BuildSuccess($"CBD Group Id: {cbdGroupId} deleted successfully.", true);
            }
            catch(Exception ex) 
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<bool>($"An error occurred while deleting CBD Group Id: {cbdGroupId}: {ex.Message}");
            }
        }


    }
}
