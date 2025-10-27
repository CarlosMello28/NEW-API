using Microsoft.EntityFrameworkCore;
using NovaAPI.Data.Context;
using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;

namespace NovaAPI.Data.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly DataContext _context;

        public DoctorRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
        {
            return await _context.Doctors.Include(d => d.Clinic).ToListAsync();
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsByClinicIdAsync(int clinicId)
        {
            return await _context.Doctors
                .Where(d => d.ClinicId == clinicId)
                .Include(d => d.Clinic)
                .ToListAsync();
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            return await _context.Doctors
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Doctor?> GetDoctorByCrmAsync(string crm)
        {
            return await _context.Doctors
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Crm == crm);
        }

        public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
            return doctor;
        }

        public async Task<Doctor> UpdateDoctorAsync(Doctor doctor)
        {
            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();
            return doctor;
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return false;

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
