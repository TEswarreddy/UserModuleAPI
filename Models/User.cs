using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserModuleAPI.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public Guid Id {get;set;} = Guid.NewGuid();

        [Required , MaxLength(150)]
        public string FullName {get;set;}

        [Required,EmailAddress, MaxLength(150)]
        public string Email{get;set;}

        [Required,Phone]
        public string PhoneNumber{get;set;}

        [Required,MaxLength(500)]
        public string Password {get;set;}

        public bool IsEmailVerified { get; set; } = false;
        public bool IsPhoneVerified { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }

        public int FailedLoginAttempts { get; set; } = 0;
        public DateTime? LockoutEnd { get; set; }

        public UserProfile? UserProfile {get;set;} 
        public LoyaltyAccount? LoyaltyAccount{get;set;}

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    }
}