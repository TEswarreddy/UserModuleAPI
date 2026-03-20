namespace UserModuleAPI.DTOs
{
    public class AuditLogResponseDto
    {
        public Guid Id { get; set; }
        public string UserEmail { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
        public Guid? EntityId { get; set; }
        public string Severity { get; set; }
        public string Description { get; set; }
        public string IPAddress { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}