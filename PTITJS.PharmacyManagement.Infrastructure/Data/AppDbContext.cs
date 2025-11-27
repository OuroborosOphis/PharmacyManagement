using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PTITJS.PharmacyManagement.Infrastructure.Data
{
    using PTITJS.PharmacyManagement.Application.Common;

    public partial class AppDbContext : DbContext
    {
        private readonly ICurrentUserService? _currentUser;

        public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUserService? currentUser = null) : base(options)
        {
            _currentUser = currentUser;
        }

        public DbSet<Domain.Entities.Medicine>? Medicines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // delegate audit-specific model configuration to the auditing partial
            ConfigureAuditModel(modelBuilder);

            // Configure entity mappings here if needed
        }

        partial void ConfigureAuditModel(ModelBuilder modelBuilder);
    }
}
