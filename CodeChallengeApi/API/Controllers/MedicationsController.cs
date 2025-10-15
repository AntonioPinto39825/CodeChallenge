using MedicationsAPI.DTOs;
using MedicationsAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedicationCodeChallenge.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicationsController : ControllerBase
    {
        private readonly IMedicationService _service;

        public MedicationsController(IMedicationService service)
        {
            _service = service;
        }

        /// <summary>
        /// lists all medications
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicationDto>>> GetAll()
        {
            var medications = await _service.GetAllAsync();
            return Ok(medications);
        }

        /// <summary>
        /// lists a medication by id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<MedicationDto>> GetById(int id)
        {
            var medication = await _service.GetByIdAsync(id);
            if (medication == null)
                return NotFound(new { message = "Medication not found" });

            return Ok(medication);
        }

        /// <summary>
        /// creates a new medication
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<MedicationDto>> Create(CreateMedicationDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // <summary>
        /// deletes a medication
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound(new { message = "Medication not found" });

            return NoContent();
        }
    }
}