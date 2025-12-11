using AutoMapper;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.UserAccessibleDepartmentDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using System.Transactions;

namespace EPICS.Server.Application.Dependency.Service
{
    public class UserAccessibleService : BaseRepository<UserAccessible>, IUserAccessibleService
    {
        private readonly IMapper _mapper;
        public UserAccessibleService(EPicsDbContext context) : base(context)
        {
        }
        public async Task<ResultResponse<List<GetUserAccessibleDTO>>> GetAllUserAccessible()
        {
            try
            {
                var userAccessibles = await GetAllAsync();

                if (userAccessibles == null || userAccessibles.Count == 0)
                    return ResponseHelper.BuildFailure<List<GetUserAccessibleDTO>>("No User Accessibles Found");

                var userAccessibleDTO = _mapper.Map<List<GetUserAccessibleDTO>>(userAccessibles);

                return ResponseHelper.BuildSuccess("User Accessibles retrieved successfully", userAccessibleDTO);
            }
            catch(Exception ex) 
            {
                return ResponseHelper.BuildFailure<List<GetUserAccessibleDTO>>($"An error occurred while retrieving UserAccessibles: {ex.Message}");
            }
        }

        public async Task<ResultResponse<List<GetUserAccessibleDTO>>> GetUserAccessibleByUserId(string userID)
        {
            try
            {
                var userAccessiblesDTO = await GetUserAccessiblesToListAsync(ua => ua.UserId == userID);
                if (userAccessiblesDTO == null || userAccessiblesDTO.Count == 0)
                    return ResponseHelper.BuildFailure<List<GetUserAccessibleDTO>>("No User Accessibles Found");

                return ResponseHelper.BuildSuccess($"User Id: {userID} User Accessible retrieved successfully", userAccessiblesDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<List<GetUserAccessibleDTO>>($"An error occured while retrieving User Accessibles by User Id {userID}");
            }
        }

        public async Task<ResultResponse<GetUserAccessibleDTO>> CreateUserAccessible(CreateUserAccessibleDTO userAccessibleDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var userAccessible = _mapper.Map<UserAccessible>(userAccessibleDTO);

                await SaveAsync(userAccessible);

                var savedEntity = _mapper.Map<GetUserAccessibleDTO>(userAccessibleDTO);

                await transaction.CommitAsync();
                return ResponseHelper.BuildSuccess("User Accessible Created Successfully", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetUserAccessibleDTO>($"An error occurred while creating User Accessible: {ex.Message}");
            }
        }


        public async Task<ResultResponse<GetUserAccessibleDTO>> UpdateUserAccessible(UpdateUserAccessibleDTO userAccessibleDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var userAccessible = await GetByIntIdAsync(userAccessibleDTO.Id);
                if (userAccessible == null)
                    return ResponseHelper.BuildFailure<GetUserAccessibleDTO>($"User Accessible with Id {userAccessibleDTO.Id} not found.");

                _mapper.Map(userAccessibleDTO, userAccessible);

                await SaveAsync(userAccessible);

                var savedEntity = _mapper.Map<GetUserAccessibleDTO>(userAccessible);

                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess("User Accessible Updated successfully", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetUserAccessibleDTO>($"An error occurred while updating User Accessible: {ex.Message}");
            }
        }

        public async Task<ResultResponse<bool>> DeleteUserAccessibleById(int id)
        {
            var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingUserAccessible = await GetByIntIdAsync(id);
                if (existingUserAccessible == null)
                    return ResponseHelper.BuildFailure<bool>($"User Accessible Id: {id} not found for deletion");

                Delete(existingUserAccessible);
                await transaction.CommitAsync();
                return ResponseHelper.BuildSuccess($"User Accessible Id: {id} deleted successfully", true);
            }
            catch(Exception ex) 
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<bool>($"An error occurred while deleting User Accessible Id: {id}: {ex.Message}");
            }
        }



        #region Private Methods
        private async Task<List<GetUserAccessibleDTO>> GetUserAccessiblesToListAsync(
      Expression<Func<UserAccessible, bool>>? filter = null)
        {
            IQueryable<UserAccessible> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            var entities = await query.ToListAsync();

            // Map domain entities to DTOs
            return _mapper.Map<List<GetUserAccessibleDTO>>(entities);
        }


        #endregion
    }
}
