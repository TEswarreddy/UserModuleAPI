using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UserModuleAPI.Models
{
    [Table("Roles")]
    public class Role
    {
        [Key]
        public Guid Id {get;set;}=Guid.NewGuid();

        [Required,MaxLength(50)]
        public string Name {get;set;}

        [MaxLength(250)]
        public string Description {get;set;}

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        ICollection<UserRole> UserRoles {get;set;}
        public ICollection<RolePermission> RolePermissions { get; set; }
    }
}