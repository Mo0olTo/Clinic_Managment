using AutoMapper;
using Clinic_Managment.DTOs.Clinics;
using Clinic_Managment.Entities;
using Clinic_Managment.Exceptions;
using Clinic_Managment.Repositories.Interfaces;
using Clinic_Managment.Services.Interfaces;

namespace Clinic_Managment.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenaricRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenaricRepository<Clinic> clinicRepository, IMapper mapper )
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);

            if (clinic is null) return false;

            clinic.IsActive = dto.IsActive;

            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;

        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            //Validatiions

            if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name, ct))
            {
                throw new ConflictException($"Clinic with Name {dto.Name} is Already Exists");
            }

            var clinic = _mapper.Map<Clinic>(dto);

            await _clinicRepository.AddAsync(clinic, ct);

            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);
            if (clinic is null) return false;

            var result = await _clinicRepository.DeleteAsync(clinic, ct) > 0;
            return result;

        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinic);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);

            if (clinic is null) return false;

            //Validation for is exists or not 
            if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name, ct))
            {
                throw new ConflictException($"Clinic with Name {dto.Name} is Already Exists");
            }

            _mapper.Map(dto, clinic);

            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;

            return result;


        }
    }
}
