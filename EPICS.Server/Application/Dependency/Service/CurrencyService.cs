using AutoMapper;
using Azure.Identity;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.CurrencyDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;
using System.Transactions;

namespace EPICS.Server.Application.Dependency.Service
{
    public class CurrencyService : BaseRepository<Currency>, ICurrencyService
    {
        private readonly IMapper _mapper;
        public CurrencyService(EPicsDbContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }


        public async Task<ResultResponse<List<GetCurrencyDTO>>> GetAllCurrency()
        {
            try
            {
                var currencies = await GetAllAsync();
                if (currencies == null || currencies.Count <= 0)
                    return ResponseHelper.BuildFailure<List<GetCurrencyDTO>>($"No Currencies found");

                var currenciesDTO = _mapper.Map<List<GetCurrencyDTO>>(currencies);

                return ResponseHelper.BuildSuccess("Currencies retrieved successfully", currenciesDTO);
                    
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<List<GetCurrencyDTO>>($"An error occurred while retrieving all Currency: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetCurrencyDTO>> GetCurrencyById(int currencyId)
        {
            try
            {
                var currency = await GetByIntIdAsync(currencyId);
                if (currency == null)
                    return ResponseHelper.BuildFailure<GetCurrencyDTO>($"Currency Id: {currencyId} not found");
                
                var currencyDTO = _mapper.Map<GetCurrencyDTO>(currency);

                return ResponseHelper.BuildSuccess($"Currency Id: {currencyDTO.CurrencyId} retrieved successfully", currencyDTO);
            }
            catch (Exception ex) 
            {
                return ResponseHelper.BuildFailure<GetCurrencyDTO>($"An error occurred while retrieving all Currency: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetCurrencyDTO>> CreateCurrency(CreateCurrencyDTO currencyDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var currency = _mapper.Map<Currency>(currencyDTO);

                await SaveAsync(currency);

                var savedEntity = _mapper.Map<GetCurrencyDTO>(currency);

                await transaction.CommitAsync();


                return ResponseHelper.BuildSuccess($"Currency created successfully.", savedEntity);
            }
            catch (Exception ex) 
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetCurrencyDTO>($"Ann error occurred while creating Currency: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetCurrencyDTO>> UpdateCurrency(UpdateCurrencyDTO currencyDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var currency = await GetByIntIdAsync(currencyDTO.CurrencyId);
                if (currency == null)
                    return ResponseHelper.BuildFailure<GetCurrencyDTO>($"Currency with Id: {currencyDTO.CurrencyId} not found");

                _mapper.Map(currencyDTO, currency);

                await SaveAsync(currency);

                var savedEntity = _mapper.Map<GetCurrencyDTO>(currency);

                await transaction.CommitAsync();


                return ResponseHelper.BuildSuccess($"Currency updated successfully.", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetCurrencyDTO>($"An error occurred while updating Currency: {ex.Message}");

            }
        }

        public async Task<ResultResponse<bool>> DeleteCurrencyById(int currencyId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingCurrency = await GetByIntIdAsync(currencyId); 
                if (existingCurrency == null)
                    return ResponseHelper.BuildFailure<bool>($"Currency Id: {currencyId} not found for deletion");

                Delete(existingCurrency);

                await transaction.CommitAsync();
                return ResponseHelper.BuildSuccess($"Currency Id: {currencyId} deleted successfully", true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<bool>($"An error occurred while deleting Currency Id: {currencyId}");
            }
        }

    }
}
