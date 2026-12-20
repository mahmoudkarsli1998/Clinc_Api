using AutoMapper;
using Clinc_Api.DTOs.Clinics;
using Clinc_Api.Entities;
using Clinc_Api.Repositories.Interfaces;
using Clinc_Api.Services.Interfaces;

namespace Clinc_Api.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository, IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClincDto>> GetAllClinicsAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClincDto>>(clinics);
        }

        public async Task<ClincDto?> GetClinicByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            return clinic is null ? null : _mapper.Map<ClincDto>(clinic);
        }

        public async Task<ClincDto> CreateClinicAsync(CreateClinicDto createClinicDto, CancellationToken ct = default)
        {
            var clinic = _mapper.Map<Clinic>(createClinicDto);
            await _clinicRepository.AddAsync(clinic, ct);
            return _mapper.Map<ClincDto>(clinic);
        }

        public async Task<bool> UpdateClinicAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            _mapper.Map(updateClinicDto, clinic);
            await _clinicRepository.UpdateAsync(clinic, ct);
            return true;
        }

        public async Task<bool> UpdateClinicStatusAsync(int id, UpdateClinicStatusDto updateClinicStatusDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            _mapper.Map(updateClinicStatusDto, clinic);
            clinic.IsActive = updateClinicStatusDto.IsActive;
            await _clinicRepository.UpdateAsync(clinic, ct);
            return true;
        }

        public async Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            await _clinicRepository.DeleteAsync(clinic, ct);
            return true;
        }
    }
}
