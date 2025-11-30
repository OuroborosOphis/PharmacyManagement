using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
// using PTITJS.PharmacyManagement.Domain.Repositories;

namespace PTITJS.PharmacyManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // use in memory
            // services.AddDbContext<Data.PharmacyContext>(options =>
            //     options.UseInMemoryDatabase("PharmacyDb"));

            // Register DbContext using configured connection string
            services.AddDbContext<Data.PharmacyContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Generic repository registration (infrastructure)
            services.AddScoped(typeof(Repositories.Interfaces.IGenericRepository<>), typeof(Repositories.GenericRepository<>));

            // Unit of Work
            services.AddScoped<UnitOfWork.Interfaces.IUnitOfWork, UnitOfWork.Implementations.UnitOfWork>();

            return services;
        }
    }
}
