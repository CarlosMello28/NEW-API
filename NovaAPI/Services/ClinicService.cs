using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Services
{
    public class ClinicService : IClinicService
    {
        private readonly IClinicRepository _clinicRepository;

        public ClinicService(IClinicRepository clinicRepository)
        {
            _clinicRepository = clinicRepository;
        }

        public async Task<IEnumerable<Clinic>> GetAllClinicsAsync()
        {
            return await _clinicRepository.GetAllClinicsAsync();
        }

        public async Task<Clinic?> GetClinicByIdAsync(int id)
        {
            return await _clinicRepository.GetClinicByIdAsync(id);
        }

        public async Task<Clinic> CreateClinicAsync(Clinic clinic)
        {
            return await _clinicRepository.CreateClinicAsync(clinic);
        }

        public async Task<Clinic> UpdateClinicAsync(Clinic clinic)
        {
            return await _clinicRepository.UpdateClinicAsync(clinic);
        }

        public async Task<bool> DeleteClinicAsync(int id)
        {
            return await _clinicRepository.DeleteClinicAsync(id);
        }
    }
}
