using EPICS.Server.Application.DTO.CurrencyDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface ICurrencyService : IBaseRepository<Currency>
    {
        Task<ResultResponse<List<GetCurrencyDTO>>> GetAllCurrency();

        Task<ResultResponse<GetCurrencyDTO>> GetCurrencyById(int currencyId);

        Task<ResultResponse<GetCurrencyDTO>> CreateCurrency(CreateCurrencyDTO currencyDTO);

        Task<ResultResponse<GetCurrencyDTO>> UpdateCurrency(UpdateCurrencyDTO currencyDTO);

        Task<ResultResponse<bool>> DeleteCurrencyById(int currencyId);
    }
}
