using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UserModuleAPI.Models
{
    [Table("UserProfiles")]
    public class UserProfile
    {
        [Key]
        public Guid Id{get;set;} = Guid.NewGuid();

        [Required]
        public Guid UserId {get;set;}

        [Required]
        public DateTime DateOfBirth {get;set;}

        [Required, MaxLength(20)]
        public string Gender {get;set;}

        [Required,MaxLength(50)]
        public string PassportNumber {get;set;}

        [Required,MaxLength(100)]
        public string Nationality {get;set;}

        [Required,MaxLength(200)]
        public string Address{get;set;}

        [Required]
        public string City { get; set; }

        [Required]
        public string Country { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        
        [ForeignKey(nameof(UserId))]
        public User User {get;set;}
    }
}