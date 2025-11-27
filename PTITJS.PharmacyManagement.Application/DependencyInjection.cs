using Microsoft.Extensions.DependencyInjection;
using AutoMapper;

namespace PTITJS.PharmacyManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register AutoMapper using manual profile registration to avoid requiring
            // AutoMapper.Extensions package in this project.
            services.AddAutoMapper(cfg => cfg.AddProfile<Mapping.MappingProfile>());
            services.AddScoped(typeof(Interfaces.IGenericService<,>), typeof(Services.GenericService<,>));
            return services;
        }
    }
}
