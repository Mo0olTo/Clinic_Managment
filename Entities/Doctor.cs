using Clinic_Managment.Enums;

namespace Clinic_Managment.Entities
{
    public class Doctor : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string phone { get; set; } = null!;
        public DoctorTitle Title { get; set; }

        public int YearsOfExperience { get; set; }

        public int ClinicId { get; set; }
        public Clinic Clinics { get; set; } = null!;



    }
}
