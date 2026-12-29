using AutoMapper;
using Clinic_Managment.DTOs.Clinics;
using Clinic_Managment.DTOs.Doctors;
using Clinic_Managment.Entities;

namespace Clinic_Managment.Profiles
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            MapClinic();
            MapDoctors();

        }

        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }

        private void MapDoctors()
        {
            CreateMap<Doctor, DoctorDto>().ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
