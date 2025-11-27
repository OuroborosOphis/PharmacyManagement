using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using PTITJS.PharmacyManagement.Domain.Repositories;

namespace PTITJS.PharmacyManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // For the template we use InMemory DB. Swap to SQL Server or PostgreSQL in real projects.
            services.AddDbContext<Data.AppDbContext>(opt => opt.UseInMemoryDatabase("PharmacyDb"));

            services.AddScoped(typeof(IGenericRepository<>), typeof(Repositories.GenericRepository<>));

            return services;
        }
    }
}
