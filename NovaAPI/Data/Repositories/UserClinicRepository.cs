using Microsoft.EntityFrameworkCore;
using NovaAPI.Data.Context;
using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;

namespace NovaAPI.Data.Repositories
{
    public class UserClinicRepository : IUserClinicRepository
    {
        private readonly DataContext _context;

        public UserClinicRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserClinic>> GetAllUserClinicsAsync()
        {
            return await _context.UserClinics
                .Include(uc => uc.User)
                .Include(uc => uc.Clinic)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserClinic>> GetUserClinicsByUserIdAsync(int userId)
        {
            return await _context.UserClinics
                .Where(uc => uc.UserId == userId)
                .Include(uc => uc.User)
                .Include(uc => uc.Clinic)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserClinic>> GetUserClinicsByClinicIdAsync(int clinicId)
        {
            return await _context.UserClinics
                .Where(uc => uc.ClinicId == clinicId)
                .Include(uc => uc.User)
                .Include(uc => uc.Clinic)
                .ToListAsync();
        }

        public async Task<UserClinic?> GetUserClinicByIdAsync(int id)
        {
            return await _context.UserClinics
                .Include(uc => uc.User)
                .Include(uc => uc.Clinic)
                .FirstOrDefaultAsync(uc => uc.Id == id);
        }

        public async Task<UserClinic> CreateUserClinicAsync(UserClinic userClinic)
        {
            _context.UserClinics.Add(userClinic);
            await _context.SaveChangesAsync();
            return userClinic;
        }

        public async Task<UserClinic> UpdateUserClinicAsync(UserClinic userClinic)
        {
            _context.UserClinics.Update(userClinic);
            await _context.SaveChangesAsync();
            return userClinic;
        }

        public async Task<bool> DeleteUserClinicAsync(int id)
        {
            var userClinic = await _context.UserClinics.FindAsync(id);
            if (userClinic == null) return false;

            _context.UserClinics.Remove(userClinic);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
