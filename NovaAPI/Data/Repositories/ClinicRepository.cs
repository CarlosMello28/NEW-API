using Microsoft.EntityFrameworkCore;
using NovaAPI.Data.Context;
using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;

namespace NovaAPI.Data.Repositories
{
    public class ClinicRepository : IClinicRepository
    {
        private readonly DataContext _context;

        public ClinicRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Clinic>> GetAllClinicsAsync()
        {
            return await _context.Clinics.ToListAsync();
        }

        public async Task<Clinic?> GetClinicByIdAsync(int id)
        {
            return await _context.Clinics.FindAsync(id);
        }

        public async Task<Clinic> CreateClinicAsync(Clinic clinic)
        {
            _context.Clinics.Add(clinic);
            await _context.SaveChangesAsync();
            return clinic;
        }

        public async Task<Clinic> UpdateClinicAsync(Clinic clinic)
        {
            _context.Clinics.Update(clinic);
            await _context.SaveChangesAsync();
            return clinic;
        }

        public async Task<bool> DeleteClinicAsync(int id)
        {
            var clinic = await _context.Clinics.FindAsync(id);
            if (clinic == null) return false;

            _context.Clinics.Remove(clinic);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
