using System.ComponentModel.DataAnnotations;

namespace NovaAPI.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        
        [Required]
        public int ClinicId { get; set; }
        
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string Specialty { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string Crm { get; set; } = string.Empty;
        
        [MaxLength(255)]
        public string? Email { get; set; }
        
        [MaxLength(20)]
        public string? Phone { get; set; }
        
        public bool IsAvailable { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual Clinic Clinic { get; set; } = null!;
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
