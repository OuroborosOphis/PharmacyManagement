
using Microsoft.EntityFrameworkCore;
using PTITJS.PharmacyManagement.Infrastructure;
using PTITJS.PharmacyManagement.Application;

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
            builder.Services.AddSwaggerGen();

            // Register application and infrastructure layers
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddApplication();

            // Current user service to expose current request's user info to lower layers
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<Application.Common.ICurrentUserService, Common.CurrentUserService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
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

