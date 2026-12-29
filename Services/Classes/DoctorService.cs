using AutoMapper;
using Clinic_Managment.Context;
using Clinic_Managment.DTOs.Doctors;
using Clinic_Managment.Entities;
using Clinic_Managment.Exceptions;
using Clinic_Managment.Repositories.Interfaces;
using Clinic_Managment.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic_Managment.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenaricRepository<Doctor> _doctorRepository;
        private readonly IMapper _mapper;
        private readonly ClinicDbContext _context;

        public DoctorService(IGenaricRepository<Doctor> doctorRepository, IMapper mapper , ClinicDbContext context )
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
            _context = context;
        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {


            if (await _doctorRepository.AnyAsync(d => d.phone == dto.Phone, ct))
            {
                throw new ConflictException($"The Doctor Name {dto.Phone} is Already Exists");
            }

            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email, ct))
            {
                throw new ConflictException($"The Doctor Email {dto.Email} is Already Exists");
            }
            var doctor = _mapper.Map<Doctor>(dto);

            await _doctorRepository.AddAsync(doctor, ct);

            var createdDoctor = await GetByIdWithClinicAsync(doctor.Id , ct);
            return _mapper.Map<DoctorDto>(createdDoctor);

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);
            if (doctor is null) return false;

            var result = await _doctorRepository.DeleteAsync(doctor, ct) > 0;
            return result;

        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctor);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);

       

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);

            if (doctor is null) return false;


            if (await _doctorRepository.AnyAsync(d => d.phone == dto.Phone, ct))
            {
                throw new ConflictException($"The Doctor Phone {dto.Phone} is Already Exists");
            }

            _mapper.Map(dto, doctor);
            var result = await _doctorRepository.UpdateAsync(doctor, ct) > 0;
            return result;
        }


        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _context.Doctors .Include(d => d.Clinic)
                                          .FirstOrDefaultAsync(d => d.Id == id, ct);
        }

    }
}
