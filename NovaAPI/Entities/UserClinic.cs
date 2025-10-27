using System.ComponentModel.DataAnnotations;

namespace NovaAPI.Entities
{
    public class UserClinic
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public int ClinicId { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Clinic Clinic { get; set; } = null!;
    }
}
