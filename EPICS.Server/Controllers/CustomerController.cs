using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.CustomerDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPICS.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("GetAllCustomer")]
        public async Task<IActionResult> GetAllCustomer()
        {
            try
            {
                var result = await _customerService.GetAllCustomer();
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred getting all cusotmer: {ex.Message}");
            }
        }

        [HttpGet("GetCustomerById/{customerId}")]
        public async Task<IActionResult> GetCustomerById(long customerId)
        {
            if (customerId <= 0)
                return BadRequest("Invalid Id provided");
            try
            {
                var result = await _customerService.GetCustomerById(customerId);
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex) 
            {
                return StatusCode(500, $"An error occurred on getting Customer Id: {customerId}");
            }
        }

        [HttpPost("CreateCustomer")]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDTO customerDTO)
        {
            if (customerDTO == null || customerDTO.CustomerId != 0)
                return BadRequest("Customer is null or Id must be 0 when creating");

            try
            {
                var result = await _customerService.CreateCustomer(customerDTO);

                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating Customer: {ex.Message}");
            }
        }

        [HttpPut("UpdateCustomer")]
        public async Task<IActionResult> UpdateCustomer([FromBody] UpdateCustomerDTO customerDTO)
        {
            if (customerDTO == null || customerDTO.CustomerId == 0)
                return BadRequest("Customer is nul or Id must be greater than 0 when updating");

            try
            {
                var result = await _customerService.UpdateCustomer(customerDTO);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while updating Customer: {ex.Message}");
            }
        }

        [HttpDelete("DeleteCustomerById/{customerId}")]
        public async Task<IActionResult> DeleteCustomerById(long customerId)
        {
            if (customerId <= 0)
                return BadRequest("Invalid Id provided");

            try
            {
                var result = await _customerService.DeleteCustomerById(customerId);

                if (result.Success)
                    return Ok(result);

                return BadRequest(result);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while deleting Customer Id: {customerId} : {ex.Message}");
            }
        }


    }
}