using UserModuleAPI.Repositories.Interfaces.Commands;
using UserModuleAPI.Repositories.Interfaces.Queries;
namespace UserModuleAPI.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IUserCommandRepository UserCommands { get; }
        IUserQueryRepository UserQueries { get; }

        IRoleCommandRepository RoleCommands { get; }
        IRoleQueryRepository RoleQueries { get; }

        IPermissionCommandRepository PermissionCommands { get; }
        IPermissionQueryRepository PermissionQueries { get; }

        IUserProfileCommandRepository UserProfileCommands { get; }
        IUserProfileQueryRepository UserProfileQueries { get; }

        IUserRoleCommandRepository UserRoleCommands { get; }
        IUserRoleQueryRepository UserRoleQueries { get; }

        IRolePermissionCommandRepository RolePermissionCommands { get; }
        IRolePermissionQueryRepository RolePermissionQueries { get; }

        IRefreshTokenCommandRepository RefreshTokenCommands { get; }
        IRefreshTokenQueryRepository RefreshTokenQueries { get; }

        ILoyaltyAccountCommandRepository LoyaltyAccountCommands { get; }
        ILoyaltyAccountQueryRepository LoyaltyAccountQueries { get; }

        ILoyaltyTierCommandRepository LoyaltyTierCommands { get; }
        ILoyaltyTierQueryRepository LoyaltyTierQueries { get; }

        IAuditLogCommandRepository AuditLogCommands { get; }
        IAuditLogQueryRepository AuditLogQueries { get; }

        Task<int> CommitAsync();
    }
}