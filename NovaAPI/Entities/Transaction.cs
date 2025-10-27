using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NovaAPI.Entities
{
    public class Transaction
    {
        public int Id { get; set; }
        
        [Required]
        public int ClinicId { get; set; }
        
        [Required]
        public int AppointmentId { get; set; }
        
        [Required]
        public int PatientId { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = string.Empty;
        
        [MaxLength(20)]
        public string Status { get; set; } = "pending";
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual Clinic Clinic { get; set; } = null!;
        public virtual Appointment Appointment { get; set; } = null!;
        public virtual Patient Patient { get; set; } = null!;
    }
}
