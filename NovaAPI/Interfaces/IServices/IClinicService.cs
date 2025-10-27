using NovaAPI.Entities;

namespace NovaAPI.Interfaces.IServices
{
    public interface IClinicService
    {
        Task<IEnumerable<Clinic>> GetAllClinicsAsync();
        Task<Clinic?> GetClinicByIdAsync(int id);
        Task<Clinic> CreateClinicAsync(Clinic clinic);
        Task<Clinic> UpdateClinicAsync(Clinic clinic);
        Task<bool> DeleteClinicAsync(int id);
    }
}
