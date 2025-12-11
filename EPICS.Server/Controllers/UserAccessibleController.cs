using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.UserAccessibleDepartmentDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EPICS.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAccessibleController : ControllerBase
    {
        private readonly IUserAccessibleService _userAccessibleSerivce;

        public UserAccessibleController(IUserAccessibleService userAccessibleSerivce)
        {
            _userAccessibleSerivce = userAccessibleSerivce;
        }

        [HttpGet("GetAllUserAccessible")]
        public async Task<IActionResult> GetAllUserAccessible()
        {
            try
            {
                var result = await _userAccessibleSerivce.GetAllUserAccessible();
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred Getting all User Accessibles {ex.Message}");
            }
        }

        [HttpGet("GetUserAccessibleByUserId/{userId}")]
        public async Task<IActionResult> GetUserAccessibleByUserId(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest("Invalid Id provided");

            try
            {
                var result = await _userAccessibleSerivce.GetUserAccessibleByUserId(userId);
                if (result.Success)
                    return Ok(result);

                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred Getting User Accessible UserId: {userId}");
            }
        }

        [HttpPost("CreateUserAccessible")]
        public async Task<IActionResult> CreateUserAccessible([FromBody] CreateUserAccessibleDTO userAccessibleDTO)
        {
            if (userAccessibleDTO == null || userAccessibleDTO.Id != 0)
                return BadRequest("User Accessible is null or Id musb be 0 when creating");

            try
            {
                var result = await _userAccessibleSerivce.CreateUserAccessible(userAccessibleDTO);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating User Accessible");
            }
        }

        [HttpPut("UpdateUserAccessible")]
        public async Task<IActionResult> UpdateUserAccessible([FromBody] UpdateUserAccessibleDTO userAccessibleDTO)
        {
            if (userAccessibleDTO == null || userAccessibleDTO.Id == 0)
                return BadRequest("User Accessibly is null or Id must be greater than 0 when updating");

            try
            {
                var result = await _userAccessibleSerivce.UpdateUserAccessible(userAccessibleDTO);

                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch(Exception ex) 
            {
                return StatusCode(500, $"An error occurred while updating User Accessible: {ex.Message}");
            }
        }

        [HttpDelete("DeleteUserAccessibleById/{id}")]
        public async Task<IActionResult> DeleteuserAccessibleById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Id provided");

            try
            {
                var result = await _userAccessibleSerivce.DeleteUserAccessibleById(id);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while deleting User Accessible By Id: {id} : {ex.Message}");
            }
        }
    }
}
