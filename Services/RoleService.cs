using UserModuleAPI.Models;
using UserModuleAPI.DTOs;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.Configurations.Context;
using UserModuleAPI.Exceptions;

namespace UserModuleAPI.Services
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IUserContext _userContext;

        public RoleService(
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IUserContext userContext)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _userContext = userContext;
        }

        public async Task CreateRoleAsync(RoleDto dto)
        {
            var existingRole = await _unitOfWork
                .RoleQueries
                .GetRoleByNameAsync(dto.Name.Trim());

            if (existingRole != null)
                throw new RoleAlreadyExistsException(dto.Name);

            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.RoleCommands.AddAsync(role);

            await _auditService.LogAsync(new CreateAuditLogDto
            {
                UserId = _userContext.UserId,
                UserEmail = _userContext.Email,
                Action = "Role Created",
                EntityName = "Role",
                EntityId = role.Id,
                Severity = "Info",
                Description = $"{_userContext.Email} created role '{role.Name}'",
                IPAddress = _userContext.IPAddress
            });

            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateRoleAsync(RoleDto roleDto)
        {
            var role = await _unitOfWork
                .RoleQueries
                .GetRoleByNameAsync(roleDto.Name);

            if (role == null)
                throw new RoleNotFoundException();

            role.Description = roleDto.Description;

            await _unitOfWork.RoleCommands.UpdateAsync(role);

            await _auditService.LogAsync(new CreateAuditLogDto
            {
                UserId = _userContext.UserId,
                UserEmail = _userContext.Email,
                Action = "Role Updated",
                EntityName = "Role",
                EntityId = role.Id,
                Severity = "Info",
                Description = $"{_userContext.Email} updated role '{role.Name}'",
                IPAddress = _userContext.IPAddress
            });

            await _unitOfWork.CommitAsync();
        }

        public async Task DeleteRoleAsync(DeleteRoleDto roleDto)
        {
            var role = await _unitOfWork
                .RoleQueries
                .GetRoleByNameAsync(roleDto.Name);

            if (role == null)
                throw new RoleNotFoundException();

            await _unitOfWork.RoleCommands.DeleteAsync(role);

            await _auditService.LogAsync(new CreateAuditLogDto
            {
                UserId = _userContext.UserId,
                UserEmail = _userContext.Email,
                Action = "Role Deleted",
                EntityName = "Role",
                EntityId = role.Id,
                Severity = "Critical",
                Description = $"{_userContext.Email} deleted role '{role.Name}'",
                IPAddress = _userContext.IPAddress
            });

            await _unitOfWork.CommitAsync();
        }
    }
}