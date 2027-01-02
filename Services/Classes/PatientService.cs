using AutoMapper;
using Clinic_Managment.DTOs.Patients;
using Clinic_Managment.Entities;
using Clinic_Managment.Repositories.Interfaces;
using Clinic_Managment.Services.Interfaces;
using Clinic_Managment.Exceptions;

namespace Clinic_Managment.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IGenaricRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IGenaricRepository<Patient> patientRepository , IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }


        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {


            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
            {

                throw new ConflictException($"Patient Phone {dto.Phone} is already exists , add another number");        
            }

            var patient = _mapper.Map<Patient>(dto);
            await _patientRepository.AddAsync(patient, ct);

            return _mapper.Map<PatientDto>(patient);

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);
            if (patient is null) return false;

            var result = await _patientRepository.DeleteAsync(patient, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {

            var patients = await _patientRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if (patient is null) return false;

            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
            {

                throw new ConflictException($"Patient Phone {dto.Phone} is already exists , add another number");
            }

            _mapper.Map(dto, patient);

            var result = await _patientRepository.UpdateAsync(patient , ct) > 0;

            return result;
        }
    }
}
