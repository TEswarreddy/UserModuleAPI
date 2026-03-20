using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserModuleAPI.DTOs
{
    public class UpdateProfileDto
    {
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

    }
}