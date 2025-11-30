using Microsoft.EntityFrameworkCore;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Infrastructure.Configurations;

namespace PTITJS.PharmacyManagement.Infrastructure.Data
{
    using PTITJS.PharmacyManagement.Infrastructure.Common;

    public partial class PharmacyContext : DbContext
    {
        private readonly CurrentUser? _currentUser;

        public PharmacyContext(DbContextOptions<PharmacyContext> options, CurrentUser? currentUser = null) : base(options)
        {
            _currentUser = currentUser;
        }

        public DbSet<Medicine>? Medicines { get; set; }
        public DbSet<User>? Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureBaseEntity(modelBuilder);

            modelBuilder.ApplyConfiguration(new MedicineConfiguration());
        }

        partial void ConfigureAuditModel(ModelBuilder modelBuilder);
        partial void ConfigureBaseEntity(ModelBuilder modelBuilder);
    }
}
