using UserModuleAPI.Models;
using UserModuleAPI.DTOs;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.Configurations.Context;
using UserModuleAPI.Exceptions;

namespace UserModuleAPI.Services
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IUserContext _userContext;

        public UserRoleService(
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IUserContext userContext)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _userContext = userContext;
        }

        public async Task AssignRoleToUserAsync(AssignRoleDto dto)
        {
            //  Query user
            var user = await _unitOfWork
                .UserQueries
                .GetByIdAsync(dto.UserId);

            if (user == null)
                throw new UserNotFoundException();

            //  Query role
            var role = await _unitOfWork
                .RoleQueries
                .GetByIdAsync(dto.RoleId);

            if (role == null)
                throw new RoleNotFoundException();

            //  Check if already assigned
            var exists = await _unitOfWork
                .UserRoleQueries
                .UserRoleExists(dto.UserId, dto.RoleId);

            if (exists)
                return;

            var userRole = new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                RoleId = dto.RoleId,
                AssignedAt = DateTime.UtcNow
            };

            //  Command
            await _unitOfWork
                .UserRoleCommands
                .AddAsync(userRole);

            //  Audit
            await _auditService.LogAsync(new CreateAuditLogDto
            {
                UserId = _userContext.UserId,
                UserEmail = _userContext.Email,
                Action = "Role Assigned to User",
                EntityName = "UserRole",
                EntityId = userRole.Id,
                Severity = "Info",
                Description = $"{_userContext.Email} assigned role '{role.Name}' to user '{user.Email}'",
                IPAddress = _userContext.IPAddress
            });

            //  Commit
            await _unitOfWork.CommitAsync();
        }
    }
}