using Clinic_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_Managment.Configurations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);

            builder.Property(d => d.phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(d => d.phone).IsUnique();

            builder.Property(d => d.Email).IsRequired().HasMaxLength(100);
            builder.HasIndex(d => d.Email).IsUnique();

            builder.Property(d => d.Title).HasMaxLength(20)
                    .HasConversion<string>();
                    

            builder.HasOne(c => c.Clinics)
                   .WithMany(d => d.Doctors)
                   .HasForeignKey(d => d.ClinicId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
