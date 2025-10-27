using NovaAPI.Entities;

namespace NovaAPI.Interfaces.IRepositories
{
    public interface IUserClinicRepository
    {
        Task<IEnumerable<UserClinic>> GetAllUserClinicsAsync();
        Task<IEnumerable<UserClinic>> GetUserClinicsByUserIdAsync(int userId);
        Task<IEnumerable<UserClinic>> GetUserClinicsByClinicIdAsync(int clinicId);
        Task<UserClinic?> GetUserClinicByIdAsync(int id);
        Task<UserClinic> CreateUserClinicAsync(UserClinic userClinic);
        Task<UserClinic> UpdateUserClinicAsync(UserClinic userClinic);
        Task<bool> DeleteUserClinicAsync(int id);
    }
}
