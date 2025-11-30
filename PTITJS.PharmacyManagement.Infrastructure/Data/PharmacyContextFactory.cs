using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace PTITJS.PharmacyManagement.Infrastructure.Data
{
    public class PharmacyContextFactory : IDesignTimeDbContextFactory<PharmacyContext>
    {
        public PharmacyContext CreateDbContext(string[] args)
        {
            // Try to locate the WebAPI project's appsettings.json
            var basePath = AppContext.BaseDirectory;

            var projectPath = Path.Combine(Directory.GetCurrentDirectory(), "..");

            var possiblePaths = new[] {
                Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "PTITJS.PharmacyManagement.WebAPI", "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "PTITJS.PharmacyManagement.WebAPI", "appsettings.json")
            };

            string? settingsFile = null;
            foreach (var p in possiblePaths)
            {
                var full = Path.GetFullPath(p);
                if (File.Exists(full))
                {
                    settingsFile = full;
                    break;
                }
            }

            var builder = new ConfigurationBuilder();
            if (settingsFile != null)
            {
                builder.AddJsonFile(settingsFile, optional: false, reloadOnChange: false);
            }
            else
            {
                // Fallback: allow environment variables
                builder.AddEnvironmentVariables();
            }

            var configuration = builder.Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection") ?? Environment.GetEnvironmentVariable("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Could not find a connection string named 'DefaultConnection' in appsettings.json or environment variables. Provide a valid connection string to create migrations.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<PharmacyContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new PharmacyContext(optionsBuilder.Options);
        }
    }
}
