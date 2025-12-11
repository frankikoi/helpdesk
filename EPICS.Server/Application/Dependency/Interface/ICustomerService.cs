using EPICS.Server.Application.DTO.CustomerDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface ICustomerService : IBaseRepository<Customer>
    {
        Task<ResultResponse<List<GetCustomerDTO>>> GetAllCustomer();

        Task<ResultResponse<GetCustomerDTO>> GetCustomerById(long customerId);

        Task<ResultResponse<GetCustomerDTO>> CreateCustomer(CreateCustomerDTO customerDTO);

        Task<ResultResponse<GetCustomerDTO>> UpdateCustomer(UpdateCustomerDTO customerDTO);

        Task<ResultResponse<bool>> DeleteCustomerById(long customerId);
    }
}
