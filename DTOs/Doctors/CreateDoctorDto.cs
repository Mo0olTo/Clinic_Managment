using Clinic_Managment.Enums;

namespace Clinic_Managment.DTOs.Doctors
{
    public class CreateDoctorDto
    {
        public string FullName { get; set; }

        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DoctorTitle Title { get; set; } 

        public int YearsOfExperience { get; set; }

        public int ClinicId { get; set; }
    }
}
