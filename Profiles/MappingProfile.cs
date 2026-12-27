using AutoMapper;
using Clinic_Managment.DTOs.Clinics;
using Clinic_Managment.Entities;

namespace Clinic_Managment.Profiles
{
    public class MappingProfile :Profile
    {

        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();


        }
    }
}
