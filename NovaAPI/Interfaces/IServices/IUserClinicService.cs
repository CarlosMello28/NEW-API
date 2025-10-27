using NovaAPI.Entities;

namespace NovaAPI.Interfaces.IServices
{
    public interface IUserClinicService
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
