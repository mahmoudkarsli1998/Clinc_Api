using AutoMapper;
using Clinc_Api.DTOs.Doctors;
using Clinc_Api.Entities;
using Clinc_Api.Exceptions;
using Clinc_Api.Repositories.Interfaces;
using Clinc_Api.Services.Interfaces;

namespace Clinc_Api.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository, IGenericRepository<Clinic> clinicRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, ct);
            return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto createDoctorDto, CancellationToken ct = default)
        {
            await CheckClinicExistsAsync(createDoctorDto.ClinicId, ct);

            if (await _doctorRepository.ExistsAsync(d => d.Email == createDoctorDto.Email, ct))
                throw new ConflictException($"A doctor with email '{createDoctorDto.Email}' already exists.");

            if (await _doctorRepository.ExistsAsync(d => d.Phone == createDoctorDto.Phone, ct))
                throw new ConflictException($"A doctor with phone '{createDoctorDto.Phone}' already exists.");

            var doctor = _mapper.Map<Doctor>(createDoctorDto);
            await _doctorRepository.AddAsync(doctor, ct);

            // Read it again with its clinic so the response has the ClinicName
            var createdDoctor = await _doctorRepository.GetByIdWithClinicAsync(doctor.Id, ct);
            return _mapper.Map<DoctorDto>(createdDoctor);
        }

        public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            await CheckClinicExistsAsync(updateDoctorDto.ClinicId, ct);

            if (await _doctorRepository.ExistsAsync(d => d.Email == updateDoctorDto.Email && d.Id != id, ct))
                throw new ConflictException($"A doctor with email '{updateDoctorDto.Email}' already exists.");

            if (await _doctorRepository.ExistsAsync(d => d.Phone == updateDoctorDto.Phone && d.Id != id, ct))
                throw new ConflictException($"A doctor with phone '{updateDoctorDto.Phone}' already exists.");

            _mapper.Map(updateDoctorDto, doctor);
            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }

        public async Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            await _doctorRepository.DeleteAsync(doctor, ct);
            return true;
        }

        private async Task CheckClinicExistsAsync(int clinicId, CancellationToken ct)
        {
            if (!await _clinicRepository.ExistsAsync(c => c.Id == clinicId, ct))
                throw new BadRequestException($"Clinic with id {clinicId} does not exist.");
        }
    }
}
