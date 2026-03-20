using UserModuleAPI.Models;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.DTOs;

namespace UserModuleAPI.Services
{
    public class AuditService : IAuditService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task LogAsync(CreateAuditLogDto dto)
        {
            var log = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                UserEmail = dto.UserEmail,
                Action = dto.Action,
                EntityName = dto.EntityName,
                EntityId = dto.EntityId,
                Severity = dto.Severity,
                Description = dto.Description,
                IPAddress = dto.IPAddress,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.AuditLogCommands.AddAsync(log);
            
        }

        public async Task<List<AuditLogResponseDto>> GetUserAuditLogsAsync(Guid userId)
        {
            var logs = await _unitOfWork
                .AuditLogQueries
                .GetUserLogsAsync(userId);

            return logs.Select(MapToDto).ToList();
        }

        public async Task<List<AuditLogResponseDto>> GetAllLogsAsync()
        {
            var logs = await _unitOfWork
                .AuditLogQueries
                .GetAllAsync();

            return logs.Select(MapToDto).ToList();
        }

        public async Task<List<AuditLogResponseDto>> GetEntityAuditLogsAsync(
            string entityName,
            Guid entityId)
        {
            var logs = await _unitOfWork
                .AuditLogQueries
                .GetEntityLogsAsync(entityName, entityId);

            return logs.Select(MapToDto).ToList();
        }

        private AuditLogResponseDto MapToDto(AuditLog log)
        {
            return new AuditLogResponseDto
            {
                Id = log.Id,
                UserEmail = log.UserEmail,
                Action = log.Action,
                EntityName = log.EntityName,
                EntityId = log.EntityId,
                Severity = log.Severity,
                Description = log.Description,
                IPAddress = log.IPAddress,
                CreatedAt = log.CreatedAt
            };
        }
    }
}