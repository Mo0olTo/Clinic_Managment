using Clinic_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_Managment.Configurations
{
    public class PatientConfigurations : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(p => p.FullName).HasMaxLength(100).IsRequired();

            builder.Property(p => p.Phone).HasMaxLength(20);
            builder.HasIndex(p => p.Phone).IsUnique();

            builder.Property(p => p.Email).HasMaxLength(100);

            builder.Property(p => p.DateOfBirth).IsRequired();

            builder.Property(p => p.Gender).IsRequired();



        }
    }
}
