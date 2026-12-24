using Clinc_Api.DTOs.Clinics;
using Clinc_Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Clinc_Api.Controllers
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
        public async Task<ActionResult<IEnumerable<ClincDto>>> GetAll(CancellationToken ct)
        {
            var clinics = await _clinicService.GetAllClinicsAsync(ct);
            return Ok(clinics);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClincDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetClinicByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }

        [HttpPost]
        public async Task<ActionResult<ClincDto>> Create(CreateClinicDto createClinicDto, CancellationToken ct)
        {
            var clinic = await _clinicService.CreateClinicAsync(createClinicDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateClinicDto updateClinicDto, CancellationToken ct)
        {
            var updated = await _clinicService.UpdateClinicAsync(id, updateClinicDto, ct);
            return updated ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateClinicStatusDto updateClinicStatusDto, CancellationToken ct)
        {
            var updated = await _clinicService.UpdateClinicStatusAsync(id, updateClinicStatusDto, ct);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var deleted = await _clinicService.DeleteClinicAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}
