using Clinic_Managment.Context;
using Clinic_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinic_Managment.DataSeeding
{
    public static class ClinicDataSeeder 
    {

        public static async Task SeedAsync(ClinicDbContext dbContext, string filepath, ILogger logger, CancellationToken ct = default)
        {

            if (! await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filepath, "clinics.json");

                dbContext.Clinics.AddRange(clinics);

                logger.LogInformation($"Seeded {clinics.Count} clinics");
            }

            if (!await dbContext.Patients.AnyAsync(ct))
            {
                var patients = LoadFromJson<Patient>(filepath, "patients.json");

                dbContext.Patients.AddRange(patients);

                logger.LogInformation($"Seeded {patients.Count} Patients");
            }


            if (dbContext.ChangeTracker.HasChanges())
            {
                await dbContext.SaveChangesAsync(ct);
            
            }

        }

           
        private static List<T> LoadFromJson<T>(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);

            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Seed File Not Found :{path}");
            }

            var data = File.ReadAllText(path);
            var options = new JsonSerializerOptions(){ PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>( data, options) ?? [];
            

        }
    }
}
