using Clinic_Managment.Enums;

namespace Clinic_Managment.Entities
{
    public class Patient:BaseEntity
    {

        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
