using System.ComponentModel.DataAnnotations;

namespace UserModuleAPI.Configurations
{
    public class JwtSettings
    {
        [Required]
        public string Key { get; init; }

        [Required]
        public  string Issuer { get; init; }

        [Required]
        public  string Audience { get; init; }

        [Range(1, int.MaxValue)]
        public int ExpiryMinutes { get; init; }
    }
}