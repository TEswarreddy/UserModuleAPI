using UserModuleAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace UserModuleAPI.DataLayer
{
   public class DbInitializer
    {
        public async Task SeedAsync(AppDbContext context)
        {
            await context.Database.MigrateAsync();

            if (!context.Roles.Any())
                await SeedRoles(context);

            if (!context.Permissions.Any())
                await SeedPermissions(context);

            await SeedRolePermissions(context);
        }

        // ================================
        // 1️ ROLES
        // ================================
        private async Task SeedRoles(AppDbContext context)
        {
            var roles = new List<Role>
            {
                new Role { Id = Guid.NewGuid(), Name = "SystemAdmin", Description = "Full system control", CreatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), Name = "OperationsManager", Description = "Manage flights & schedules", CreatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), Name = "PricingAnalyst", Description = "Manage pricing engine", CreatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), Name = "CallCenterAgent", Description = "Handle bookings & cancellations", CreatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), Name = "GroundStaff", Description = "Check-in & boarding", CreatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), Name = "Customer", Description = "Passenger access", CreatedAt = DateTime.UtcNow }
            };

            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }

        // ================================
        // 2️ PERMISSIONS
        // ================================
        private async Task SeedPermissions(AppDbContext context)
        {
            var permissions = new List<string>
            {
                // Flight
                "Flight.Create","Flight.Update","Flight.Cancel","Flight.View",

                // Booking
                "Booking.Create","Booking.Modify","Booking.Cancel","Booking.View",

                // Pricing Engine
                "Pricing.UpdateRules","Pricing.Override","Pricing.View",

                // Seat Management
                "Seat.Assign","Seat.Release","Seat.Block","Seat.View",

                // Loyalty
                "Loyalty.Manage","Loyalty.Redeem","Loyalty.View",

                // Check-In & Boarding
                "CheckIn.Perform","Boarding.Perform",

                // Reports & Audit
                "Report.View","Audit.View",

                // User & Role
                "User.Manage","Role.Manage"
            };

            foreach (var perm in permissions)
            {
                await context.Permissions.AddAsync(new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = perm,
                    Description = $"{perm} permission"
                });
            }

            await context.SaveChangesAsync();
        }

        // ================================
        // 3️ ROLE → PERMISSION MAPPING
        // ================================
        private  async Task SeedRolePermissions(AppDbContext context)
        {
            var roles = await context.Roles.ToListAsync();
            var permissions = await context.Permissions.ToListAsync();

            var systemAdmin = roles.First(r => r.Name == "SystemAdmin");
            var operations = roles.First(r => r.Name == "OperationsManager");
            var pricing = roles.First(r => r.Name == "PricingAnalyst");
            var agent = roles.First(r => r.Name == "CallCenterAgent");
            var ground = roles.First(r => r.Name == "GroundStaff");
            var customer = roles.First(r => r.Name == "Customer");

            // System Admin → ALL permissions
            foreach (var perm in permissions)
            {
                await context.RolePermissions.AddAsync(new RolePermission
                {
                    RoleId = systemAdmin.Id,
                    PermissionId = perm.Id
                });
            }

            // Operations Manager
            AssignPermissions(context, operations.Id,
                permissions.Where(p => p.Name.StartsWith("Flight.") ||
                                    p.Name.StartsWith("Seat.") ||
                                    p.Name == "Report.View"));

            // Pricing Analyst
            AssignPermissions(context, pricing.Id,
                permissions.Where(p => p.Name.StartsWith("Pricing.") ||
                                    p.Name == "Report.View"));

            // Call Center Agent
            AssignPermissions(context, agent.Id,
                permissions.Where(p => p.Name.StartsWith("Booking.") ||
                                    p.Name.StartsWith("Seat.View") ||
                                    p.Name.StartsWith("Loyalty.View")));

            // Ground Staff
            AssignPermissions(context, ground.Id,
                permissions.Where(p => p.Name.StartsWith("CheckIn.") ||
                                    p.Name.StartsWith("Boarding.") ||
                                    p.Name == "Seat.View"));

            // Customer
            AssignPermissions(context, customer.Id,
                permissions.Where(p => p.Name == "Booking.Create" ||
                                    p.Name == "Booking.View" ||
                                    p.Name == "Loyalty.View"));

            await context.SaveChangesAsync();
        }

        private void AssignPermissions(AppDbContext context, Guid roleId, IEnumerable<Permission> permissions)
        {
            foreach (var perm in permissions)
            {
                context.RolePermissions.Add(new RolePermission
                {
                    RoleId = roleId,
                    PermissionId = perm.Id
                });
            }
        }
    }
}