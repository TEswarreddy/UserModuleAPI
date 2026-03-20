using UserModuleAPI.Models;
using UserModuleAPI.DTOs;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.Helpers;
using UserModuleAPI.Exceptions;
using System.Security.Cryptography;

namespace UserModuleAPI.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtHelper _jwtHelper;

        public RefreshTokenService(
            IUnitOfWork unitOfWork,
            IJwtHelper jwtHelper)
        {
            _unitOfWork = unitOfWork;
            _jwtHelper = jwtHelper;
        }

        public async Task<string> CreateAsync(User user)
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var token = Convert.ToBase64String(randomBytes);

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.RefreshTokenCommands.AddAsync(refreshToken);
            await _unitOfWork.CommitAsync();

            return token;
        }

        public async Task<AuthResponseDto> RefreshAsync(string token)
        {
            var storedToken = await _unitOfWork
                .RefreshTokenQueries
                .GetRefreshTokenAsync(token);

            if (storedToken == null)
                throw new InvalidRefreshTokenException("Invalid refresh token.");

            if (storedToken.IsRevoked)
                throw new InvalidRefreshTokenException("Refresh token revoked.");

            if (storedToken.ExpiresAt < DateTime.UtcNow)
                throw new InvalidRefreshTokenException("Refresh token expired.");

            if (storedToken.User == null)
                throw new InvalidRefreshTokenException("Associated user not found.");

            var user = storedToken.User;

            var roles = await _unitOfWork
                .UserRoleQueries
                .GetUserRolesAsync(user.Id);

            var permissions = await _unitOfWork
                .RolePermissionQueries
                .GetPermissionsByUserIdAsync(user.Id);

            var newAccessToken = _jwtHelper.GenerateToken(user, roles, permissions);

            // Token Rotation
            storedToken.IsRevoked = true;
            await _unitOfWork.RefreshTokenCommands.UpdateAsync(storedToken);

            var newRefreshToken = await CreateAsync(user);

            await _unitOfWork.CommitAsync();

            return new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }
    }
}