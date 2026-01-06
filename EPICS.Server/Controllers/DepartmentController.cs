using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.Dependency.Service;
using EPICS.Server.Application.DTO.DepartmentDTO;
using EPICS.Server.Application.DTO.UserTypeDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPICS.Server.Controllers
{
    [Authorize(Roles = "Administrator")]
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }


        [HttpGet("GetAllDepartment")]
        public async Task<IActionResult> GetAllDepartment()
        {
            try
            {
                var result = await _departmentService.GetAllDepartment();
                if (result.Success)
                {
                    return Ok(result);
                }
                return NotFound(result);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return StatusCode(500, $"An error occurred getting all department: {ex.Message}");
            }
        }

        [HttpGet("GetDepartmentById/{departmentId}")]
        public async Task<IActionResult> GetDepartmentById(int departmentId)
        {
            if (departmentId <= 0)
                return BadRequest("Invalid ID provided.");

            try
            {
                if (departmentId <= 0)
                    return BadRequest("Invalid ID provided.");

                var result = await _departmentService.GetDepartmentById(departmentId);
                if (result.Success)
                {
                    return Ok(result);
                }
                return NotFound(result);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return StatusCode(500, $"An error occurred Department by Id: {departmentId}: {ex.Message}");
            }
        }

        // CREATE
        [HttpPost("CreateDepartment")]
        public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentDTO departmentDTO)
        {
            var isDepartmentValid = await _departmentService.ValidateForCreate(departmentDTO);
            if (!isDepartmentValid.Success)
                return BadRequest(new { message = isDepartmentValid.Message });

            try
            {
                var result = await _departmentService.CreateDepartment(departmentDTO);
                if (result.Success)
                    return Ok(result); 

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating Department: {ex.Message}");
            }
        }

        // UPDATE
        [HttpPut("UpdateDepartment")]
        public async Task<IActionResult> UpdateDepartment([FromBody] UpdateDepartmentDTO departmentDTO)
        {
            if (departmentDTO == null || departmentDTO.DepartmentId == 0)
                return BadRequest("Department is null or Id must be greater than 0 when updating.");

            try
            {
                var result = await _departmentService.UpdateDepartment(departmentDTO);
                if (result.Success)
                    return Ok(result);

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while updating Department: {ex.Message}");
            }
        }

        [HttpDelete("DeleteDepartmentById/{departmentId}")]
        public async Task<IActionResult> DeleteDepartmentById(int departmentId)
        {
            if (departmentId <= 0)
                return BadRequest("Invalid ID provided.");

            try
            {
                var result = await _departmentService.DeleteDepartmentById(departmentId);
                if (result.Success)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return StatusCode(500, $"An error occurred Deleting Department by Id {departmentId}: {ex.Message}");
            }
        }
    }
}
