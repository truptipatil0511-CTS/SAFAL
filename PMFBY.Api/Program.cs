using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using PMFBY.Application.Interfaces;
using PMFBY.Application.Services;
using PMFBY.Infrastructure.AI;
using PMFBY.Infrastructure.Persistence;

namespace PMFBY.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var configuration = builder.Configuration;
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                                   ?? configuration["ConnectionStrings:DefaultConnection"];

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                // Fallback to LocalDB for development if not set
                connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=PMFBY_ClaimsDB;Trusted_Connection=True;MultipleActiveResultSets=true";
            }

            builder.Services.AddDbContext<PMFBYDbContext>(options =>
                options.UseSqlServer(connectionString, sql => sql.MigrationsAssembly("PMFBY.Infrastructure")));

            // Repositories
            builder.Services.AddScoped<IClaimsRepository, ClaimsRepository>();
            builder.Services.AddScoped<IFarmerRepository, PMFBY.Infrastructure.Persistence.FarmerRepository>();
            builder.Services.AddScoped<IFarmRepository, PMFBY.Infrastructure.Persistence.FarmRepository>();
            builder.Services.AddScoped<IOfficerRepository, PMFBY.Infrastructure.Persistence.OfficerRepository>();
            builder.Services.AddScoped<IClaimDecisionRepository, PMFBY.Infrastructure.Persistence.ClaimDecisionRepository>();
            builder.Services.AddScoped<IAIAnalysisRepository, PMFBY.Infrastructure.Persistence.AIAnalysisRepository>();
            builder.Services.AddScoped<IContextualDataRepository, PMFBY.Infrastructure.Persistence.ContextualDataRepository>();
            builder.Services.AddScoped<IExplainabilityRepository, PMFBY.Infrastructure.Persistence.ExplainabilityRepository>();
            builder.Services.AddScoped<IAuditLogRepository, PMFBY.Infrastructure.Persistence.AuditLogRepository>();

            // AI service
            builder.Services.AddSingleton<IClaimsAnalysisService, PMFBY.Infrastructure.AI.OpenAiClaimsAnalysisService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
