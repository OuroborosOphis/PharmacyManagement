using Microsoft.EntityFrameworkCore;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Infrastructure.Common;

namespace PTITJS.PharmacyManagement.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static readonly Guid RoleAdminId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        public static readonly Guid RoleSupplierId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        public static readonly Guid RolePurchaserId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        public static readonly Guid RoleInventoryId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

        public static readonly Guid AdminUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        public static async Task SeedAsync(PharmacyContext db, CancellationToken ct = default)
        {
            await SeedRolesAsync(db, ct);
            await SeedAdminAsync(db, ct);
        }

        private static async Task SeedRolesAsync(PharmacyContext db, CancellationToken ct)
        {
            var hasAny = await db.Roles.AsNoTracking().AnyAsync(ct);
            if (hasAny) return;

            db.Roles.AddRange(
                new Role { Id = RoleAdminId, Name = "Admin", CreatedAt = DateTime.UtcNow },
                new Role { Id = RoleSupplierId, Name = "Supplier", CreatedAt = DateTime.UtcNow },
                new Role { Id = RolePurchaserId, Name = "Purchaser", CreatedAt = DateTime.UtcNow },
                new Role { Id = RoleInventoryId, Name = "InventoryManager", CreatedAt = DateTime.UtcNow }
            );

            await db.SaveChangesAsync(ct);
        }

        private static async Task SeedAdminAsync(PharmacyContext db, CancellationToken ct)
        {
            var exists = await db.Users.AsNoTracking()
                .AnyAsync(u => u.Id == AdminUserId || u.Username == "admin", ct);

            if (exists) return;

            var admin = new User
            {
                Id = AdminUserId,
                Username = "admin",
                FullName = "System Admin",
                IsActive = true,

                // password test: Admin@123
                PasswordHash = PasswordUtils.Hash("Admin@123"),

                // User n-1 Role
                RoleId = RoleAdminId,

                // Supplier fields -> null vì admin không phải supplier
                SupplierName = null,
                ReputationScore = null,
                PhoneNumber = null,
                Email = null,

                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                CreatedById = null,
                UpdatedById = null
            };

            db.Users.Add(admin);
            await db.SaveChangesAsync(ct);
        }
    }
}
