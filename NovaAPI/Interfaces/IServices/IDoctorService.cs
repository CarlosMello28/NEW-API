using NovaAPI.Entities;

namespace NovaAPI.Interfaces.IServices
{
    public interface IDoctorService
    {
        Task<IEnumerable<Doctor>> GetAllDoctorsAsync();
        Task<IEnumerable<Doctor>> GetDoctorsByClinicIdAsync(int clinicId);
        Task<Doctor?> GetDoctorByIdAsync(int id);
        Task<Doctor?> GetDoctorByCrmAsync(string crm);
        Task<Doctor> CreateDoctorAsync(Doctor doctor);
        Task<Doctor> UpdateDoctorAsync(Doctor doctor);
        Task<bool> DeleteDoctorAsync(int id);
        Task<IEnumerable<Doctor>> GetAvailableDoctorsAsync(int clinicId);
    }
}
