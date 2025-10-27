using Microsoft.EntityFrameworkCore;
using NovaAPI.Entities;

namespace NovaAPI.Data.Context
{
    public class DataContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<UserClinic> UserClinics { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuração da entidade User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Role).HasMaxLength(50).HasDefaultValue("user");
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("NOW()");
                entity.HasIndex(u => u.Email).IsUnique();
            });

            // Configuração da entidade Clinic
            modelBuilder.Entity<Clinic>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(255);
                entity.Property(c => c.Address).IsRequired();
                entity.Property(c => c.Phone).HasMaxLength(20);
                entity.Property(c => c.Email).HasMaxLength(255);
                entity.Property(c => c.CreatedAt).HasDefaultValueSql("NOW()");
            });

            // Configuração da entidade UserClinic
            modelBuilder.Entity<UserClinic>(entity =>
            {
                entity.HasKey(uc => uc.Id);
                entity.Property(uc => uc.Role).IsRequired().HasMaxLength(50);
                entity.Property(uc => uc.CreatedAt).HasDefaultValueSql("NOW()");
                
                entity.HasOne(uc => uc.User)
                    .WithMany(u => u.UserClinics)
                    .HasForeignKey(uc => uc.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(uc => uc.Clinic)
                    .WithMany(c => c.UserClinics)
                    .HasForeignKey(uc => uc.ClinicId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuração da entidade Patient
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(255);
                entity.Property(p => p.Email).HasMaxLength(255);
                entity.Property(p => p.Phone).HasMaxLength(20);
                entity.Property(p => p.Cpf).IsRequired().HasMaxLength(14);
                entity.Property(p => p.Address);
                entity.Property(p => p.Status).HasMaxLength(20).HasDefaultValue("active");
                entity.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");
                
                entity.HasOne(p => p.Clinic)
                    .WithMany(c => c.Patients)
                    .HasForeignKey(p => p.ClinicId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuração da entidade Doctor
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Name).IsRequired().HasMaxLength(255);
                entity.Property(d => d.Specialty).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Crm).IsRequired().HasMaxLength(20);
                entity.Property(d => d.Email).HasMaxLength(255);
                entity.Property(d => d.Phone).HasMaxLength(20);
                entity.Property(d => d.IsAvailable).HasDefaultValue(true);
                entity.Property(d => d.CreatedAt).HasDefaultValueSql("NOW()");
                
                entity.HasOne(d => d.Clinic)
                    .WithMany(c => c.Doctors)
                    .HasForeignKey(d => d.ClinicId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuração da entidade Appointment
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.AppointmentDate).IsRequired();
                entity.Property(a => a.AppointmentTime).IsRequired();
                entity.Property(a => a.Duration).HasDefaultValue(30);
                entity.Property(a => a.Type).IsRequired().HasMaxLength(100);
                entity.Property(a => a.Reason);
                entity.Property(a => a.Status).HasMaxLength(20).HasDefaultValue("pending");
                entity.Property(a => a.CreatedAt).HasDefaultValueSql("NOW()");
                
                entity.HasOne(a => a.Clinic)
                    .WithMany(c => c.Appointments)
                    .HasForeignKey(a => a.ClinicId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(a => a.Patient)
                    .WithMany(p => p.Appointments)
                    .HasForeignKey(a => a.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(a => a.Doctor)
                    .WithMany(d => d.Appointments)
                    .HasForeignKey(a => a.DoctorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuração da entidade Transaction
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Amount).IsRequired().HasColumnType("decimal(10,2)");
                entity.Property(t => t.PaymentMethod).IsRequired().HasMaxLength(50);
                entity.Property(t => t.Status).HasMaxLength(20).HasDefaultValue("pending");
                entity.Property(t => t.CreatedAt).HasDefaultValueSql("NOW()");
                
                entity.HasOne(t => t.Clinic)
                    .WithMany(c => c.Transactions)
                    .HasForeignKey(t => t.ClinicId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(t => t.Appointment)
                    .WithMany(a => a.Transactions)
                    .HasForeignKey(t => t.AppointmentId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(t => t.Patient)
                    .WithMany(p => p.Transactions)
                    .HasForeignKey(t => t.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
