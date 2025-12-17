using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using PTITJS.PharmacyManagement.Application.Services.Interfaces;
using PTITJS.PharmacyManagement.Application.Services.Implementations;

namespace PTITJS.PharmacyManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => cfg.AddProfile<Mapping.MappingProfile>());
            services.AddScoped<IMedicineService, MedicineService>();
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
