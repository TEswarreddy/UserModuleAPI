using System.ComponentModel.DataAnnotations;

namespace UserModuleAPI.DTOs
{
    public class LoginDto
    {
        [Required,EmailAddress, MaxLength(150)]
        public string Email{get;set;}

        [Required,MaxLength(500)]
        public string Password {get;set;}
    }
}