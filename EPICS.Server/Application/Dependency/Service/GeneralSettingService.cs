using AutoMapper;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.GeneralSettingDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;
using System.Transactions;

namespace EPICS.Server.Application.Dependency.Service
{
    public class GeneralSettingService : BaseRepository<GeneralSetting>, IGeneralSettingService
    {
        private readonly IMapper _mapper;
        public GeneralSettingService(EPicsDbContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }
        public async Task<ResultResponse<GetGeneralSettingDTO>> GetGeneralSetting()
        {
            try
            {
                var generalSettings = await GetAllAsync();
                if (generalSettings == null || generalSettings.Count <= 0)
                    return ResponseHelper.BuildFailure<GetGeneralSettingDTO>($"No General Settings found");

                var generalSetting = generalSettings.FirstOrDefault();

                var generalSettingDTO = _mapper.Map<GetGeneralSettingDTO>(generalSetting);
                return ResponseHelper.BuildSuccess("General Setting retrieved successfully", generalSettingDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<GetGeneralSettingDTO>($"An error occurred getting General Setting: {ex.Message}");
            }
        }
        public async Task<ResultResponse<GetGeneralSettingDTO>> CreateGeneralSetting(CreateGeneralSettingDTO generalSettingDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var generalSetting = _mapper.Map<GeneralSetting>(generalSettingDTO);

                await SaveAsync(generalSetting);

                var savedEntity = _mapper.Map<GetGeneralSettingDTO>(generalSetting);

                await transaction.CommitAsync();
                return ResponseHelper.BuildSuccess($"General Settings created successfuly.", savedEntity);
            }
            catch (Exception ex) 
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetGeneralSettingDTO>($"An error occurred while creating General Setting: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetGeneralSettingDTO>> UpdateGeneralSetting(UpdateGeneralSettingDTO generalSettingDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var generalSetting = await GetByIntIdAsync(generalSettingDTO.Id);
                if (generalSetting == null)
                    return ResponseHelper.BuildFailure<GetGeneralSettingDTO>($"General Setting with Id: {generalSettingDTO.Id} not found");

                _mapper.Map(generalSettingDTO, generalSetting);

                await SaveAsync(generalSetting);

                var savedEntity = _mapper.Map<GetGeneralSettingDTO>(generalSetting);

                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess($"General Setting updated Successfully.", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetGeneralSettingDTO>($"An error occurred while updating General Setting: {ex.Message}");
            }
            }

        public async Task<ResultResponse<bool>> DeleteGeneralSetting(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingGeneralSetting = await GetByIntIdAsync(id);
                if (existingGeneralSetting == null)
                    return ResponseHelper.BuildFailure<bool>($"General Setting Id: {id} not found for deletion");

                Delete(existingGeneralSetting);

                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess($"General Setting Id: {id} deleted successfully", true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<bool>($"An error occurred while deleting General Setting Id: {id}");
            }
        }



    
    }
}
