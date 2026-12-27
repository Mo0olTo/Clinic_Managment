namespace Clinic_Managment.DTOs.Clinics
{
    public class ClinicDto
    {
        public int id { get; set; }

        public string Name { get; set; } = null!;
        public string Specialty { get; set; } = null!;

        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public bool IsActive { get; set; }

    }
}
