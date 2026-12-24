using Clinc_Api.DTOs.Doctors;

namespace Clinc_Api.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default);
        Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto createDoctorDto, CancellationToken ct = default);
        Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct = default);
        Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default);
    }
}
