using UserModuleAPI.DTOs;
using UserModuleAPI.Models;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.Helpers;
using UserModuleAPI.Exceptions;

namespace UserModuleAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAuditService _auditService;

        public UserService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _auditService = auditService;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            //  Check existing user
            var existingUser = await _unitOfWork
                .UserQueries
                .GetByEmailAsync(dto.Email);

            if (existingUser != null)
                throw new UserAlreadyExistsException(dto.Email);

            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password = _passwordHasher.HashPassword(dto.Password),
                IsActive = true,
                IsEmailVerified = false,
                IsPhoneVerified = false,
                FailedLoginAttempts = 0,
                CreatedAt = DateTime.UtcNow
            };

            //  Create user
            await _unitOfWork.UserCommands.AddAsync(user);

            //  Get default role
            var role = await _unitOfWork
                .RoleQueries
                .GetRoleByNameAsync("Customer");

            if (role == null)
                throw new DefaultRoleNotFoundException();

            var userRole = new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                RoleId = role.Id,
                AssignedAt = DateTime.UtcNow
            };

            await _unitOfWork.UserRoleCommands.AddAsync(userRole);

            //  Audit
            await _auditService.LogAsync(new CreateAuditLogDto
            {
                UserId = user.Id,
                UserEmail = user.Email,
                Action = "User Registered",
                EntityName = "User",
                EntityId = user.Id,
                Severity = "Info",
                Description = $"{user.Email} registered successfully",
                IPAddress = ""
            });

            //  Atomic commit
            await _unitOfWork.CommitAsync();
        }
    }
}