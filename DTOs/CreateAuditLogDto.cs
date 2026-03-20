namespace UserModuleAPI.DTOs
{
    public class CreateAuditLogDto
    {
        public Guid UserId { get; set; }
        public string UserEmail { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
        public Guid? EntityId { get; set; }
        public string Severity { get; set; } = "Info";
        public string Description { get; set; }
        public string IPAddress { get; set; }
    }
}