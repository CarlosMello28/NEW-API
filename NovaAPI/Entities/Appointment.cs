using System.ComponentModel.DataAnnotations;

namespace NovaAPI.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        
        [Required]
        public int ClinicId { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [Required]
        public int DoctorId { get; set; }
        
        [Required]
        public DateTime AppointmentDate { get; set; }
        
        [Required]
        public TimeSpan AppointmentTime { get; set; }
        
        public int Duration { get; set; } = 30;
        
        [Required]
        [MaxLength(100)]
        public string Type { get; set; } = string.Empty;
        
        public string? Reason { get; set; }
        
        [MaxLength(20)]
        public string Status { get; set; } = "pending";
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual Clinic Clinic { get; set; } = null!;
        public virtual Patient Patient { get; set; } = null!;
        public virtual Doctor Doctor { get; set; } = null!;
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
