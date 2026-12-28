
using Clinic_Managment.Context;
using Clinic_Managment.Profiles;
using Clinic_Managment.Repositories.Classes;
using Clinic_Managment.Repositories.Interfaces;
using Clinic_Managment.Services.Classes;
using Clinic_Managment.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic_Managment
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

            });

            //swagger
            builder.Services.AddSwaggerGen();

            //here adding mapping service
            builder.Services.AddAutoMapper(config =>
            {

                config.AddProfile(new MappingProfile());

            });

            //here calling services after making generic repository
            builder.Services.AddScoped(typeof(IGenaricRepository<>), typeof(GenaricRepository<>));
            builder.Services.AddScoped<IClinicService, ClinicService>();


            #endregion


            #region Middlewares
            var app = builder.Build();
            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();

            #endregion

        }
    }
}
