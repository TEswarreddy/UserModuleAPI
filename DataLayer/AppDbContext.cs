using Microsoft.EntityFrameworkCore;
using UserModuleAPI.Models;

namespace UserModuleAPI.DataLayer
{
    public class AppDbContext : DbContext 
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {

        }

        //Dbsets
        public DbSet<Role> Roles{get;set;}
        public DbSet<User> Users {get;set;}
        public DbSet<UserRole> UserRoles{get;set;}
        public DbSet<UserProfile> UserProfiles{get;set;}
        public DbSet<LoyaltyAccount> LoyaltyAccounts{get;set;}
        public DbSet<Permission> Permissions{get;set;}
        public DbSet<RolePermission> RolePermissions{get;set;}
        public DbSet<AuditLog> AuditLogs{get;set;}
        public DbSet<RefreshToken> RefreshTokens{get;set;}
        public DbSet<PasswordResetToken> PasswordResetTokens{get;set;}
        public DbSet<LoyaltyTier> LoyaltyTiers { get; set; }

        //data seeding
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
        }

    }
}