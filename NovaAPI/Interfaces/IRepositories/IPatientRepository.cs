using NovaAPI.Entities;

namespace NovaAPI.Interfaces.IRepositories
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllPatientsAsync();
        Task<IEnumerable<Patient>> GetPatientsByClinicIdAsync(int clinicId);
        Task<Patient?> GetPatientByIdAsync(int id);
        Task<Patient?> GetPatientByCpfAsync(string cpf);
        Task<Patient> CreatePatientAsync(Patient patient);
        Task<Patient> UpdatePatientAsync(Patient patient);
        Task<bool> DeletePatientAsync(int id);
    }
}
