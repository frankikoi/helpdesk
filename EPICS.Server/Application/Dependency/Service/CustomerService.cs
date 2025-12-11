using AutoMapper;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.CustomerDTO;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Service
{
    public class CustomerService : BaseRepository<Customer>, ICustomerService
    {
        private readonly IMapper _mapper;

        public CustomerService(EPicsDbContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }
        public async Task<ResultResponse<List<GetCustomerDTO>>> GetAllCustomer()
        {
            try
            {
                var customers = await GetAllAsync();
                if (customers == null || customers.Count <= 0)
                    return ResponseHelper.BuildFailure<List<GetCustomerDTO>>($"No Customers found");

                var customersDTO = _mapper.Map<List<GetCustomerDTO>>(customers);

                return ResponseHelper.BuildSuccess($"Customers retrieved successfully", customersDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<List<GetCustomerDTO>>($"An error occurred while retrieving all Customers: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetCustomerDTO>> GetCustomerById(long customerId)
        {
            try
            {
                var customer = await GetByLongIdAsync(customerId);
                if (customer == null)
                    return ResponseHelper.BuildFailure<GetCustomerDTO>($"Customer Id: {customerId} not found");

                var customerDTO = _mapper.Map<GetCustomerDTO>(customer);

                return ResponseHelper.BuildSuccess($"Customer Id: {customerDTO.CustomerId} retrieved successfully", customerDTO);
            }
            catch (Exception ex)
            {
                return ResponseHelper.BuildFailure<GetCustomerDTO>($"An error occurred while retrieving all Customer: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetCustomerDTO>> CreateCustomer(CreateCustomerDTO customerDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var customer = _mapper.Map<Customer>(customerDTO);

                await SaveAsync(customer);

                var savedEntity = _mapper.Map<GetCustomerDTO>(customer);

                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess($"Customer created successfully", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetCustomerDTO>($"An error occurred while creating Customer: {ex.Message}");
            }
        }

        public async Task<ResultResponse<GetCustomerDTO>> UpdateCustomer(UpdateCustomerDTO customerDTO)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var customer = await GetByLongIdAsync(customerDTO.CustomerId);
                if (customer == null)
                    return ResponseHelper.BuildFailure<GetCustomerDTO>($"Customer with Id: {customerDTO.CustomerId} not found");

                _mapper.Map(customerDTO, customer);

                await SaveAsync(customer);

                var savedEntity = _mapper.Map<GetCustomerDTO>(customer);

                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess($"Customer updated successfully.", savedEntity);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<GetCustomerDTO>($"An error occurred while updating Customer: {ex.Message}");
            }
        }


        public async Task<ResultResponse<bool>> DeleteCustomerById(long customerId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingCustomer = await GetByLongIdAsync(customerId);
                if (existingCustomer == null)
                    return ResponseHelper.BuildFailure<bool>($"Currency Id: {customerId} not found for deletion");

                Delete(existingCustomer);

                await transaction.CommitAsync();

                return ResponseHelper.BuildSuccess($"Customer Id: {customerId} deleted successfully", true);
            }
            catch (Exception ex)
            {

                await transaction.RollbackAsync();
                return ResponseHelper.BuildFailure<bool>($"An error occurred while deleting Customer Id: {customerId}");
            }
        }
    }
}
