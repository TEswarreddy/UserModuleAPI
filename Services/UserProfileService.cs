using UserModuleAPI.DTOs;
using UserModuleAPI.Models;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.Configurations.Context;

namespace UserModuleAPI.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContext _userContext;
        private readonly IAuditService _auditService;

        public UserProfileService(
            IUnitOfWork unitOfWork,
            IUserContext userContext,
            IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _userContext = userContext;
            _auditService = auditService;
        }

        public async Task UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
        {
            var profile = await _unitOfWork
                .UserProfileQueries
                .GetUserProfileAsync(userId);

            if (profile == null)
            {
                profile = new UserProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = dto.Gender,
                    PassportNumber = dto.PassportNumber,
                    Nationality = dto.Nationality,
                    Address = dto.Address,
                    City = dto.City,
                    Country = dto.Country,
                    LastUpdated = DateTime.UtcNow
                };

                await _unitOfWork.UserProfileCommands.AddAsync(profile);

                await _auditService.LogAsync(new CreateAuditLogDto
                {
                    UserId = _userContext.UserId,
                    UserEmail = _userContext.Email,
                    Action = "UserProfile Created",
                    EntityName = "UserProfile",
                    EntityId = profile.Id,
                    Severity = "Info",
                    Description = $"{_userContext.Email} created profile '{profile.Id}'",
                    IPAddress = _userContext.IPAddress
                });
            }
            else
            {
                profile.DateOfBirth = dto.DateOfBirth;
                profile.Gender = dto.Gender;
                profile.PassportNumber = dto.PassportNumber;
                profile.Nationality = dto.Nationality;
                profile.Address = dto.Address;
                profile.City = dto.City;
                profile.Country = dto.Country;
                profile.LastUpdated = DateTime.UtcNow;

                await _unitOfWork.UserProfileCommands.UpdateAsync(profile);

                await _auditService.LogAsync(new CreateAuditLogDto
                {
                    UserId = _userContext.UserId,
                    UserEmail = _userContext.Email,
                    Action = "UserProfile Updated",
                    EntityName = "UserProfile",
                    EntityId = profile.Id,
                    Severity = "Info",
                    Description = $"{_userContext.Email} updated profile '{profile.Id}'",
                    IPAddress = _userContext.IPAddress
                });
            }

            await _unitOfWork.CommitAsync();
        }
    }
}