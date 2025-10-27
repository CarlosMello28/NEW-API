using Microsoft.AspNetCore.Mvc;
using NovaAPI.Entities;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClinics()
        {
            var clinics = await _clinicService.GetAllClinicsAsync();
            return Ok(clinics);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClinicById(int id)
        {
            var clinic = await _clinicService.GetClinicByIdAsync(id);
            if (clinic == null)
                return NotFound();

            return Ok(clinic);
        }

        [HttpPost]
        public async Task<IActionResult> CreateClinic([FromBody] Clinic clinic)
        {
            try
            {
                var createdClinic = await _clinicService.CreateClinicAsync(clinic);
                return CreatedAtAction(nameof(GetClinicById), new { id = createdClinic.Id }, createdClinic);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClinic(int id, [FromBody] Clinic clinic)
        {
            if (id != clinic.Id)
                return BadRequest();

            try
            {
                var updatedClinic = await _clinicService.UpdateClinicAsync(clinic);
                return Ok(updatedClinic);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClinic(int id)
        {
            var result = await _clinicService.DeleteClinicAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
