using UserModuleAPI.DataLayer;
using UserModuleAPI.Repositories.Interfaces.Commands;
using UserModuleAPI.Repositories.Queries;
namespace UserModuleAPI.Repositories.Interfaces.Queries
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserCommandRepository UserCommands { get; }
        public IUserQueryRepository UserQueries { get; }

        public IRoleCommandRepository RoleCommands { get; }
        public IRoleQueryRepository RoleQueries { get; }

        public IPermissionCommandRepository PermissionCommands { get; }
        public IPermissionQueryRepository PermissionQueries { get; }

        public IUserProfileCommandRepository UserProfileCommands { get; }
        public IUserProfileQueryRepository UserProfileQueries { get; }

        public IUserRoleCommandRepository UserRoleCommands { get; }
        public IUserRoleQueryRepository UserRoleQueries { get; }

        public IRolePermissionCommandRepository RolePermissionCommands { get; }
        public IRolePermissionQueryRepository RolePermissionQueries { get; }

        public IRefreshTokenCommandRepository RefreshTokenCommands { get; }
        public IRefreshTokenQueryRepository RefreshTokenQueries { get; }

        public ILoyaltyAccountCommandRepository LoyaltyAccountCommands { get; }
        public ILoyaltyAccountQueryRepository LoyaltyAccountQueries { get; }

        public ILoyaltyTierCommandRepository LoyaltyTierCommands { get; }
        public ILoyaltyTierQueryRepository LoyaltyTierQueries { get; }

        public IAuditLogCommandRepository AuditLogCommands { get; }
        public IAuditLogQueryRepository AuditLogQueries { get; }

        public UnitOfWork(
            AppDbContext context,
            IUserCommandRepository userCommands,
            IUserQueryRepository userQueries,
            IRoleCommandRepository roleCommands,
            IRoleQueryRepository roleQueries,
            IPermissionCommandRepository permissionCommands,
            IPermissionQueryRepository permissionQueries,
            IUserProfileCommandRepository userProfileCommands,
            IUserProfileQueryRepository userProfileQueries,
            IUserRoleCommandRepository userRoleCommands,
            IUserRoleQueryRepository userRoleQueries,
            IRolePermissionCommandRepository rolePermissionCommands,
            IRolePermissionQueryRepository rolePermissionQueries,
            IRefreshTokenCommandRepository refreshTokenCommands,
            IRefreshTokenQueryRepository refreshTokenQueries,
            ILoyaltyAccountCommandRepository loyaltyAccountCommands,
            ILoyaltyAccountQueryRepository loyaltyAccountQueries,
            ILoyaltyTierCommandRepository loyaltyTierCommands,
            ILoyaltyTierQueryRepository loyaltyTierQueries,
            IAuditLogCommandRepository auditLogCommands,
            IAuditLogQueryRepository auditLogQueries)
        {
            _context = context;

            UserCommands = userCommands;
            UserQueries = userQueries;

            RoleCommands = roleCommands;
            RoleQueries = roleQueries;

            PermissionCommands = permissionCommands;
            PermissionQueries = permissionQueries;

            UserProfileCommands = userProfileCommands;
            UserProfileQueries = userProfileQueries;

            UserRoleCommands = userRoleCommands;
            UserRoleQueries = userRoleQueries;

            RolePermissionCommands = rolePermissionCommands;
            RolePermissionQueries = rolePermissionQueries;

            RefreshTokenCommands = refreshTokenCommands;
            RefreshTokenQueries = refreshTokenQueries;

            LoyaltyAccountCommands = loyaltyAccountCommands;
            LoyaltyAccountQueries = loyaltyAccountQueries;

            LoyaltyTierCommands = loyaltyTierCommands;
            LoyaltyTierQueries = loyaltyTierQueries;

            AuditLogCommands = auditLogCommands;
            AuditLogQueries = auditLogQueries;
        }

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}