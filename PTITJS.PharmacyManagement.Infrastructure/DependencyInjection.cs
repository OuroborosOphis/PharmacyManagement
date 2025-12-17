using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
 //using PTITJS.PharmacyManagement.Infrastructure;
using PTITJS.PharmacyManagement.Infrastructure.Data;
using PTITJS.PharmacyManagement.Infrastructure.Repositories.Interfaces;
using PTITJS.PharmacyManagement.Infrastructure.Repositories.Implementations;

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
            services.AddDbContext<PharmacyContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Generic repository registration (infrastructure)
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Unit of Work
            services.AddScoped<UnitOfWork.Interfaces.IUnitOfWork, UnitOfWork.Implementations.UnitOfWork>();

            return services;
        }
    }
}
