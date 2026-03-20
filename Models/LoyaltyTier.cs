using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UserModuleAPI.Models
{
    [Table("LoyaltyTiers")]
    public class LoyaltyTier
    {
        [Key]
        public Guid Id {get;set;}=Guid.NewGuid();

        [Required]
        public string Name { get; set; }

       
        public decimal Multiplier { get; set; }

        
        public decimal MinSpent { get; set; }

        
        public int MinFlights { get; set; }

    }
}