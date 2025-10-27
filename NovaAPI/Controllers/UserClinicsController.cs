using Microsoft.AspNetCore.Mvc;
using NovaAPI.Entities;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserClinicsController : ControllerBase
    {
        private readonly IUserClinicService _userClinicService;

        public UserClinicsController(IUserClinicService userClinicService)
        {
            _userClinicService = userClinicService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUserClinics()
        {
            var userClinics = await _userClinicService.GetAllUserClinicsAsync();
            return Ok(userClinics);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserClinicsByUserId(int userId)
        {
            var userClinics = await _userClinicService.GetUserClinicsByUserIdAsync(userId);
            return Ok(userClinics);
        }

        [HttpGet("clinic/{clinicId}")]
        public async Task<IActionResult> GetUserClinicsByClinicId(int clinicId)
        {
            var userClinics = await _userClinicService.GetUserClinicsByClinicIdAsync(clinicId);
            return Ok(userClinics);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserClinicById(int id)
        {
            var userClinic = await _userClinicService.GetUserClinicByIdAsync(id);
            if (userClinic == null)
                return NotFound();

            return Ok(userClinic);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserClinic([FromBody] UserClinic userClinic)
        {
            try
            {
                var createdUserClinic = await _userClinicService.CreateUserClinicAsync(userClinic);
                return CreatedAtAction(nameof(GetUserClinicById), new { id = createdUserClinic.Id }, createdUserClinic);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserClinic(int id, [FromBody] UserClinic userClinic)
        {
            if (id != userClinic.Id)
                return BadRequest();

            try
            {
                var updatedUserClinic = await _userClinicService.UpdateUserClinicAsync(userClinic);
                return Ok(updatedUserClinic);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserClinic(int id)
        {
            var result = await _userClinicService.DeleteUserClinicAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
