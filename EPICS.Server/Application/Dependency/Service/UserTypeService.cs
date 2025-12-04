using AutoMapper;
using Azure.Core;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.UserTypeDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Service
{
    public class UserTypeService : BaseRepository<UserType>, IUserTypeService
    {
        private readonly IMapper _mapper;
        public UserTypeService(EPicsDbContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }

        public async Task<ResultResponse<List<GetUserTypeDTO>>> GetAllUserType()
        {
            try
            {
                var userTypes = await GetAllAsync();
                if (userTypes == null || userTypes.Count < 1)
                    return ResponseHelper.BuildFailure<List<GetUserTypeDTO>>("No User Type found");

                var userTypesDTO = _mapper.Map<List<GetUserTypeDTO>>(userTypes);

                return ResponseHelper.BuildSuccess<List<GetUserTypeDTO>>("User Type retrieved successfully.", userTypesDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<List<GetUserTypeDTO>>($"An error occurred while retrieving user type: {ex.Message}");

            }
        }

        public async Task<ResultResponse<GetUserTypeDTO>> GetUserTypeById(int id)
        {
            try
            {
                var userType = await GetByIntIdAsync(id);
                if (userType == null)
                    return ResponseHelper.BuildFailure<GetUserTypeDTO>($"User Type by Id: {id} not found.");

                var userTypeDTO = _mapper.Map<GetUserTypeDTO>(userType);

                return ResponseHelper.BuildSuccess($"User Type Id: {userTypeDTO.Id} retrieved successfully.", userTypeDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<GetUserTypeDTO>($"An error occurred while retrieving User Type: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetUserTypeDTO>> SaveUserType(SaveUserTypeDTO userTypeDTO)
        {
            if (userTypeDTO == null)
                return ResponseHelper.BuildFailure<GetUserTypeDTO>("Passed User Type is null");

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                UserType userType;

                if (userTypeDTO.Id == 0)
                {
                    // Create new entity
                    userType = _mapper.Map<UserType>(userTypeDTO);
                }
                else
                {
                    // Update existing entity
                    userType = await GetByIntIdAsync(userTypeDTO.Id);
                    if (userType == null)
                    {
                        return ResponseHelper.BuildFailure<GetUserTypeDTO>(
                            $"User Type with Id {userTypeDTO.Id} not found.");
                    }

                    _mapper.Map(userTypeDTO, userType); // update fields
                }

                await SaveAsync(userType);

                await transaction.CommitAsync();

                var savedEntity = _mapper.Map<GetUserTypeDTO>(userType);
                return ResponseHelper.BuildSuccess("User Type saved successfully.", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetUserTypeDTO>($"An error occurred while saving User Type DTO info: {ex.Message}");
            }
        }

        public async Task<ResultResponse<bool>> DeleteUserTypeById(int id)
        {
            try
            {
                var existingUserType = await GetByIntIdAsync(id);
                if (existingUserType == null)
                    return ResponseHelper.BuildFailure<bool>($"Obligor info id: {id} not found for deletion.");

                Delete(existingUserType);
                return ResponseHelper.BuildSuccess("Obligor info deleted successfully.", true);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<bool>($"An error occurred while deleting obligor info: {ex.Message}");
            }


        }
    }
}
