namespace Clinic_Managment.DTOs.Patients
{
    public class CreatePatientDto
    {

        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = null!;


    }
}
