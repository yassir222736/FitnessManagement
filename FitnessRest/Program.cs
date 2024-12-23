using FitnessDL;
using FitnessDL.Repository;
using FitnessBL.Interfaces;
using FitnessBL.Services;
using Microsoft.EntityFrameworkCore;

namespace FitnessRest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // **Database Context Registreren**
            builder.Services.AddDbContext<FitnessContext>(options =>
                options.UseSqlServer(@"Data Source=LENOVOYSR\SQLEXPRESS;Initial Catalog=fitnessdbtest;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;"));

            // **Scoped Registraties**
            builder.Services.AddScoped<IFitnessRepository, FitnessRepository>();
            builder.Services.AddScoped<FitnessService>();

            // **Controllers en Swagger**
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // **Middleware Configureren**
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            // **API-controllers aan de routing koppelen**
            app.MapControllers();

            app.Run();
        }
    }
}
