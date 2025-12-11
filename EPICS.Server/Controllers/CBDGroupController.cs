using AutoMapper;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.CBDGroupDTO;
using EPICS.Server.Application.Helpers.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPICS.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CBDGroupController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ICBDGroupService _cbdGroupService;


        public CBDGroupController(IMapper mapper, ICBDGroupService cbdGroupService)
        {
            _mapper = mapper;
            _cbdGroupService = cbdGroupService;
        }

        [HttpGet("GetAllCBDGroup")]
        public async Task<IActionResult> GetAllCBDGroup()
        {
            try
            {
                var result = await _cbdGroupService.GetAllCBDGroup();
                if (result.Success)
                {
                    return Ok(result);
                }

                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred getting all CBD Group: {ex.Message} ");
            }
        }

        [HttpGet("GetCBDGroupById/{cbdGroupId}")]
        public async Task<IActionResult> GetCBDGroupById(long cbdGroupId)
        {
            if (cbdGroupId <= 0)
                return BadRequest("Invalid Id provided");

            try
            {
                var result = await _cbdGroupService.GetCBDGroupById(cbdGroupId);
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred on getting CBD Group Id: {cbdGroupId}");
            }
        }

        [HttpPost("CreateCBDGroup")]
        public async Task<IActionResult> CreateCBDGroup([FromBody] CreateCBDGroupDTO cbdGroupDTO)
        {
            if (cbdGroupDTO == null || cbdGroupDTO.CBDGroupId != 0)
                return BadRequest("CBDGroup is null or Id must be 0 when creating.");

            try
            {
                var result = await _cbdGroupService.CreateCBDGroup(cbdGroupDTO);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating CBD Group: {ex.Message}");
            }
        }

        [HttpPut("UpdateCBDGroup")]
        public async Task<IActionResult> UpdateCBDGroup([FromBody] UpdateCBDGroupDTO cbdGroupDTO)
        {
            if (cbdGroupDTO == null || cbdGroupDTO.CBDGroupId <= 0)
                return BadRequest("CBDGroup is null or Id must be greater than 0 when updating.");

            try
            {
                var result = await _cbdGroupService.UpdateCBDGroup(cbdGroupDTO);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"An error occurred while updating CBD Group: {ex.Message}");
            }
        }

        [HttpDelete("DeleteCBDGroupById/{cbdGroupId}")]
        public async Task<IActionResult> DeleteCBDGroupById(long cbdGroupId)
        {
            if (cbdGroupId <= 0)
                return BadRequest("Invalid Id provided.");

            try
            {
                var result = await _cbdGroupService.DeleteCBDGroupById(cbdGroupId);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while deleting CBD Group Id: {cbdGroupId}: {ex.Message}");
            }
        }

    }
}
