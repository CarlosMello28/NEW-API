using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorService(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
        {
            return await _doctorRepository.GetAllDoctorsAsync();
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsByClinicIdAsync(int clinicId)
        {
            return await _doctorRepository.GetDoctorsByClinicIdAsync(clinicId);
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            return await _doctorRepository.GetDoctorByIdAsync(id);
        }

        public async Task<Doctor?> GetDoctorByCrmAsync(string crm)
        {
            return await _doctorRepository.GetDoctorByCrmAsync(crm);
        }

        public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
        {
            // Verificar se o CRM já existe
            var existingDoctor = await _doctorRepository.GetDoctorByCrmAsync(doctor.Crm);
            if (existingDoctor != null)
            {
                throw new InvalidOperationException("CRM já cadastrado.");
            }

            return await _doctorRepository.CreateDoctorAsync(doctor);
        }

        public async Task<Doctor> UpdateDoctorAsync(Doctor doctor)
        {
            return await _doctorRepository.UpdateDoctorAsync(doctor);
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            return await _doctorRepository.DeleteDoctorAsync(id);
        }

        public async Task<IEnumerable<Doctor>> GetAvailableDoctorsAsync(int clinicId)
        {
            var doctors = await _doctorRepository.GetDoctorsByClinicIdAsync(clinicId);
            return doctors.Where(d => d.IsAvailable);
        }
    }
}
