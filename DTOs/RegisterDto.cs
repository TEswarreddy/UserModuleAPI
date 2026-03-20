using System.ComponentModel.DataAnnotations;

namespace UserModuleAPI.DTOs
{
    public class RegisterDto
    {
        [Required , MaxLength(150)]
        public string FullName {get;set;}

        [Required,EmailAddress, MaxLength(150)]
        public string Email{get;set;}

        [Required,Phone]
        public string PhoneNumber{get;set;}

        [Required,MaxLength(500)]
        public string Password {get;set;}
    }
}