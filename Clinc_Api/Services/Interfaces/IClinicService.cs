using Clinc_Api.DTOs.Clinics;

namespace Clinc_Api.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClincDto>> GetAllClinicsAsync(CancellationToken ct = default);
        Task<ClincDto?> GetClinicByIdAsync(int id, CancellationToken ct = default);
        Task<ClincDto> CreateClinicAsync(CreateClinicDto createClinicDto, CancellationToken ct = default);
        Task<bool> UpdateClinicAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken ct = default);
        Task<bool> UpdateClinicStatusAsync(int id, UpdateClinicStatusDto updateClinicStatusDto, CancellationToken ct = default);
        Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default);
    }
}
