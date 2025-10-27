using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Services
{
    public class UserClinicService : IUserClinicService
    {
        private readonly IUserClinicRepository _userClinicRepository;

        public UserClinicService(IUserClinicRepository userClinicRepository)
        {
            _userClinicRepository = userClinicRepository;
        }

        public async Task<IEnumerable<UserClinic>> GetAllUserClinicsAsync()
        {
            return await _userClinicRepository.GetAllUserClinicsAsync();
        }

        public async Task<IEnumerable<UserClinic>> GetUserClinicsByUserIdAsync(int userId)
        {
            return await _userClinicRepository.GetUserClinicsByUserIdAsync(userId);
        }

        public async Task<IEnumerable<UserClinic>> GetUserClinicsByClinicIdAsync(int clinicId)
        {
            return await _userClinicRepository.GetUserClinicsByClinicIdAsync(clinicId);
        }

        public async Task<UserClinic?> GetUserClinicByIdAsync(int id)
        {
            return await _userClinicRepository.GetUserClinicByIdAsync(id);
        }

        public async Task<UserClinic> CreateUserClinicAsync(UserClinic userClinic)
        {
            return await _userClinicRepository.CreateUserClinicAsync(userClinic);
        }

        public async Task<UserClinic> UpdateUserClinicAsync(UserClinic userClinic)
        {
            return await _userClinicRepository.UpdateUserClinicAsync(userClinic);
        }

        public async Task<bool> DeleteUserClinicAsync(int id)
        {
            return await _userClinicRepository.DeleteUserClinicAsync(id);
        }
    }
}
