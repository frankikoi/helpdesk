using AutoMapper;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.GeneralSettingDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPICS.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneralSettingController : ControllerBase
    {
        private readonly IGeneralSettingService _generalSettingService;

        public GeneralSettingController(IGeneralSettingService generalSettingService)
        {
            _generalSettingService = generalSettingService;
        }

        [HttpGet("GetGeneralSetting")]
        public async Task<IActionResult> GetGeneralSetting()
        {
            try
            {
                var result = await _generalSettingService.GetGeneralSetting();
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred getting General Setting: {ex.Message}");
            }
        }

        [HttpPost("CreateGeneralSetting")]
        public async Task<IActionResult> CreateGeneralSetting([FromBody] CreateGeneralSettingDTO generalSettingDTO)
        {
            if (generalSettingDTO == null || generalSettingDTO.Id != 0)
                return BadRequest("General Setting is null or Id must be 0 when creating");

            try
            {
                var result = await _generalSettingService.CreateGeneralSetting(generalSettingDTO);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating General Setting: {ex.Message}");
            }
        }

        [HttpPut("UpdateGeneralSetting")]
        public async Task<IActionResult> UpdateGeneralSetting([FromBody] UpdateGeneralSettingDTO generalSettingDTO)
        {
            if (generalSettingDTO == null || generalSettingDTO.Id != 0)
                return BadRequest("General Setting is null or Id must be greater than 0 when updating");

            try
            {
                var result = await _generalSettingService.UpdateGeneralSetting(generalSettingDTO);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while updating General Setting: {ex.Message}");
            }
        }

        [HttpDelete("DeleteGeneralSettingById/{id}")]
        public async Task<IActionResult> DeleteGeneralSettingById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Id provided");

            try
            {
                var result = await _generalSettingService.DeleteGeneralSetting(id);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while deleting General Setting Id: {id} : {ex.Message}");
            }

        }
    }
}
