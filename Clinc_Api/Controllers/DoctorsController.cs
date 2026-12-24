using Clinc_Api.DTOs.Doctors;
using Clinc_Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Clinc_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        {
            var doctors = await _doctorService.GetAllDoctorsAsync(ct);
            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto createDoctorDto, CancellationToken ct)
        {
            var doctor = await _doctorService.CreateDoctorAsync(createDoctorDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct)
        {
            var updated = await _doctorService.UpdateDoctorAsync(id, updateDoctorDto, ct);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var deleted = await _doctorService.DeleteDoctorAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}
