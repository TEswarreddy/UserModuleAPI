using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserModuleAPI.Models
{
    [Table("AuditLogs")]
    public class AuditLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // Who performed action
        [Required]
        public Guid UserId { get; set; }

        [Required, MaxLength(150)]
        public string UserEmail { get; set; }   // Snapshot (never null)

        // What happened
        [Required, MaxLength(200)]
        public string Action { get; set; }

        // On which entity
        [Required, MaxLength(100)]
        public string EntityName { get; set; }

        public Guid? EntityId { get; set; }

        // Severity level
        [Required, MaxLength(20)]
        public string Severity { get; set; } = "Info"; // Info | Warning | Critical

        // Optional short description
        [MaxLength(500)]
        public string Description { get; set; }

        // System info
        [MaxLength(45)]   
        public string IPAddress { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}