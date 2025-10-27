using System.ComponentModel.DataAnnotations;

namespace NovaAPI.Entities
{
    public class Patient
    {
        public int Id { get; set; }
        
        [Required]
        public int ClinicId { get; set; }
        
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(255)]
        public string? Email { get; set; }
        
        [MaxLength(20)]
        public string? Phone { get; set; }
        
        [Required]
        [MaxLength(14)]
        public string Cpf { get; set; } = string.Empty;
        
        public DateTime? BirthDate { get; set; }
        
        public string? Address { get; set; }
        
        [MaxLength(20)]
        public string Status { get; set; } = "active";
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual Clinic Clinic { get; set; } = null!;
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
