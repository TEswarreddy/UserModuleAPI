using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UserModuleAPI.Models
{
    [Table("UserRoles")]
    public class UserRole
    {
        [Key]
        public Guid Id {get;set;}=Guid.NewGuid();

        [Required]
        public Guid UserId{get;set;}

        [Required]
        public Guid RoleId{get;set;}

        public DateTime AssignedAt {get;set;}=DateTime.UtcNow;

        [ForeignKey(nameof(UserId))]
        public User User{get;set;}

        [ForeignKey(nameof(RoleId))]
        public Role Role{get;set;}
    }
}