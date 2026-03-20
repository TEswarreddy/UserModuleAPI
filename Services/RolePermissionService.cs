using UserModuleAPI.Models;
using UserModuleAPI.DTOs;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.Configurations.Context;
using UserModuleAPI.Exceptions;

namespace UserModuleAPI.Services
{
    public class RolePermissionService : IRolePermissionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IUserContext _userContext;

        public RolePermissionService(
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IUserContext userContext)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _userContext = userContext;
        }

        public async Task AssignPermissionToRoleAsync(AssignPermissionDto dto)
        {
            //  Query Role
            var role = await _unitOfWork
                .RoleQueries
                .GetByIdAsync(dto.RoleId);

            if (role == null)
                throw new RoleNotFoundException();

            //  Query Permission
            var permission = await _unitOfWork
                .PermissionQueries
                .GetByIdAsync(dto.PermissionId);

            if (permission == null)
                throw new PermissionNotFoundException();

            //  Check if already assigned
            var exists = await _unitOfWork
                .RolePermissionQueries
                .RolePermissionExists(dto.RoleId, dto.PermissionId);

            if (exists)
                return;

            var rolePermission = new RolePermission
            {
                Id = Guid.NewGuid(),
                RoleId = dto.RoleId,
                PermissionId = dto.PermissionId
            };

            //  Command
            await _unitOfWork
                .RolePermissionCommands
                .AddAsync(rolePermission);

            //  Audit
            await _auditService.LogAsync(new CreateAuditLogDto
            {
                UserId = _userContext.UserId,
                UserEmail = _userContext.Email,
                Action = "Permission Assigned to Role",
                EntityName = "RolePermission",
                EntityId = rolePermission.Id,
                Severity = "Info",
                Description = $"{_userContext.Email} assigned permission '{permission.Name}' to role '{role.Name}'",
                IPAddress = _userContext.IPAddress
            });

            //  Commit
            await _unitOfWork.CommitAsync();
        }
    }
}