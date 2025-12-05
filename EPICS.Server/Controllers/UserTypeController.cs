using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.DTO.UserTypeDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPICS.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserTypeController : ControllerBase
    {
        private readonly IUserTypeService _userTypeService;

        public UserTypeController(IUserTypeService userTypeService)
        {
            _userTypeService = userTypeService;
        }


        [HttpGet("GetAllUserTypes")]
        public async Task<IActionResult> GetAllUserTypes()
        {
            try
            {
                var result = await _userTypeService.GetAllUserType();
                if (result.Success)
                {
                    return Ok(result);
                }
                return NotFound(result);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return StatusCode(500, $"An error occurred Getting all User Types: {ex.Message}");
            }
        }

        [HttpGet("GetUserTypeById/{id}")]
        public async Task<IActionResult> GetUserTypeById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid ID provided.");

            try
            {
                if (id <= 0)
                    return BadRequest("Invalid ID provided.");

                var result = await _userTypeService.GetUserTypeById(id);
                if (result.Success)
                {
                    return Ok(result);
                }
                return NotFound(result);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return StatusCode(500, $"An error occurred Getting UserType by Id: {ex.Message}");
            }
        }

        [HttpPost("SaveUserType")]
        public async Task<IActionResult> SaveUserType([FromBody] SaveUserTypeDTO userTypeDTO)
        {
            if (userTypeDTO == null)
                return BadRequest("User Type cannot be null");

            try
            {
                var result = await _userTypeService.SaveUserType(userTypeDTO);
                if (result.Success)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return StatusCode(500, $"An error occurred Saving of UserType: {ex.Message}");
            }
        }

        [HttpDelete("DeleteUserTypeById/{id}")]
        public async Task<IActionResult> DeleteUserTypeById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid ID provided.");

            try
            {
                var result = await _userTypeService.DeleteUserTypeById(id);
                if (result.Success)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return StatusCode(500, $"An error occurred Deleting user type by Id {id}: {ex.Message}");
            }
        }
    }
}
