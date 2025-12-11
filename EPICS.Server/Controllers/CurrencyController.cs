using AutoMapper;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.CurrencyDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPICS.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {

        private readonly ICurrencyService _currencyService;

        public CurrencyController(ICurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        [HttpGet("GetAllCurrency")]
        public async Task<IActionResult> GetAllCurrency()
        {
            try
            {
                var result = await _currencyService.GetAllCurrency();
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred getting all currency: {ex.Message}");
            }
        }

        [HttpGet("GetCurrencyById/{currencyId}")]
        public async Task<IActionResult> GetCurrencyById(int currencyId)
        {
            if (currencyId <= 0)
                return BadRequest("Invalid Id provided");
            try
            {
                var result = await _currencyService.GetCurrencyById(currencyId);
                if(result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred on getting Currency Id: {currencyId}");
            }
        }

        [HttpPost("CreateCurrency")]
        public async Task<IActionResult> CreateCurrency([FromBody] CreateCurrencyDTO currencyDTO)
        {
            if (currencyDTO == null || currencyDTO.CurrencyId != 0)
                return BadRequest("Currency is null or Id must be 0 when creating");

            try
            {
                var result = await _currencyService.CreateCurrency(currencyDTO);
                if(result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating Currency: {ex.Message} ");

            }
        }

        [HttpPut("UpdateCurrency")]
        public async Task<IActionResult> UpdateCurrency([FromBody] UpdateCurrencyDTO currencyDTO)
        {
            if (currencyDTO == null || currencyDTO.CurrencyId == 0)
                return BadRequest("Currency is null or Id must be greater than 0 when updating");
            try
            {
                var result = await _currencyService.UpdateCurrency(currencyDTO);
                if(result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while updating Currency: {ex.Message}");
            }
        }

        [HttpDelete("DeleteCurrencyById/{currencyId}")]
        public async Task<IActionResult> DeleteCurrencyById(int currencyId)
        {
            if (currencyId <= 0)
                return BadRequest("Invalid Id provided");

            try
            {
                var result = await _currencyService.DeleteCurrencyById(currencyId);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while deleting Currency Id: {currencyId} : {ex.Message}");
            }
        }
    }
}
