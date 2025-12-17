using Microsoft.EntityFrameworkCore;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Infrastructure.Common;

namespace PTITJS.PharmacyManagement.Infrastructure.Data
{
    public partial class PharmacyContext : DbContext
    {
        private readonly CurrentUser? _currentUser;

        public PharmacyContext(DbContextOptions<PharmacyContext> options, CurrentUser? currentUser = null)
            : base(options)
        {
            _currentUser = currentUser;
        }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();

        public DbSet<NationalDrug> NationalDrugs => Set<NationalDrug>();
        public DbSet<Medicine> Medicines => Set<Medicine>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<MedicineCategory> MedicineCategories => Set<MedicineCategory>();


        public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();
        public DbSet<SupplierQuotation> SupplierQuotations => Set<SupplierQuotation>();
        public DbSet<Batch> Batches => Set<Batch>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PharmacyContext).Assembly);

   
            ConfigureBaseEntity(modelBuilder);
            ConfigureAuditModel(modelBuilder);
        }

        partial void ConfigureAuditModel(ModelBuilder modelBuilder);
        partial void ConfigureBaseEntity(ModelBuilder modelBuilder);
    }
}
