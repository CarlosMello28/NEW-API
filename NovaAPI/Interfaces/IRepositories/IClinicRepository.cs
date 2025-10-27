using NovaAPI.Entities;

namespace NovaAPI.Interfaces.IRepositories
{
    public interface IClinicRepository
    {
        Task<IEnumerable<Clinic>> GetAllClinicsAsync();
        Task<Clinic?> GetClinicByIdAsync(int id);
        Task<Clinic> CreateClinicAsync(Clinic clinic);
        Task<Clinic> UpdateClinicAsync(Clinic clinic);
        Task<bool> DeleteClinicAsync(int id);
    }
}
