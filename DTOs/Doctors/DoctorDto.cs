using Clinic_Managment.Entities;
using Clinic_Managment.Enums;

namespace Clinic_Managment.DTOs.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Title { get; set; } = null!;

        public int YearsOfExperience { get; set; }

        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

    }
}
