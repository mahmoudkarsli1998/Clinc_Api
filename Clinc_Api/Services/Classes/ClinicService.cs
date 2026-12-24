using AutoMapper;
using Clinc_Api.DTOs.Clinics;
using Clinc_Api.Entities;
using Clinc_Api.Exceptions;
using Clinc_Api.Repositories.Interfaces;
using Clinc_Api.Services.Interfaces;

namespace Clinc_Api.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository, IDoctorRepository doctorRepository, IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _doctorRepository = doctorRepository;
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
            if (await _clinicRepository.ExistsAsync(c => c.Name == createClinicDto.Name, ct))
                throw new ConflictException($"A clinic named '{createClinicDto.Name}' already exists.");

            var clinic = _mapper.Map<Clinic>(createClinicDto);
            await _clinicRepository.AddAsync(clinic, ct);
            return _mapper.Map<ClincDto>(clinic);
        }

        public async Task<bool> UpdateClinicAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            if (await _clinicRepository.ExistsAsync(c => c.Name == updateClinicDto.Name && c.Id != id, ct))
                throw new ConflictException($"A clinic named '{updateClinicDto.Name}' already exists.");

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

            if (await _doctorRepository.ExistsAsync(d => d.ClinicId == id, ct))
                throw new ConflictException($"Clinic '{clinic.Name}' still has doctors and can't be deleted.");

            await _clinicRepository.DeleteAsync(clinic, ct);
            return true;
        }
    }
}
