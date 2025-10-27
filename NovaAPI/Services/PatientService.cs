using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            return await _patientRepository.GetAllPatientsAsync();
        }

        public async Task<IEnumerable<Patient>> GetPatientsByClinicIdAsync(int clinicId)
        {
            return await _patientRepository.GetPatientsByClinicIdAsync(clinicId);
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            return await _patientRepository.GetPatientByIdAsync(id);
        }

        public async Task<Patient?> GetPatientByCpfAsync(string cpf)
        {
            return await _patientRepository.GetPatientByCpfAsync(cpf);
        }

        public async Task<Patient> CreatePatientAsync(Patient patient)
        {
            // Verificar se o CPF já existe
            var existingPatient = await _patientRepository.GetPatientByCpfAsync(patient.Cpf);
            if (existingPatient != null)
            {
                throw new InvalidOperationException("CPF já cadastrado.");
            }

            return await _patientRepository.CreatePatientAsync(patient);
        }

        public async Task<Patient> UpdatePatientAsync(Patient patient)
        {
            return await _patientRepository.UpdatePatientAsync(patient);
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            return await _patientRepository.DeletePatientAsync(id);
        }
    }
}
