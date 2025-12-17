
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PTITJS.PharmacyManagement.Application;
using PTITJS.PharmacyManagement.Infrastructure;
using PTITJS.PharmacyManagement.Infrastructure.Data;
using PTITJS.PharmacyManagement.WebAPI.Extensions;
using PTITJS.PharmacyManagement.WebAPI.Middleware;
using System;
using System.Text;

namespace PTITJS.PharmacyManagement.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            // Register application and infrastructure layers
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddApplication();

            // Configure JWT authentication (Extensions/JwtExtensions.cs)
            builder.Services.AddJwtAuthentication(builder.Configuration);

            // Current user: register concrete scoped holder and middleware will populate it.
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<Infrastructure.Common.CurrentUser>();

            var app = builder.Build();


            static async Task SeedDataAsync(WebApplication app)
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<PharmacyContext>();

                await DbSeeder.SeedAsync(db);
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthentication();

            // Populate CurrentUser from the incoming request's claims, after authentication
            app.UseMiddleware<CurrentUserMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

