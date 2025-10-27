using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository, IDoctorRepository doctorRepository)
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
        }

        public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
        {
            return await _appointmentRepository.GetAllAppointmentsAsync();
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByClinicIdAsync(int clinicId)
        {
            return await _appointmentRepository.GetAppointmentsByClinicIdAsync(clinicId);
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByPatientIdAsync(int patientId)
        {
            return await _appointmentRepository.GetAppointmentsByPatientIdAsync(patientId);
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctorIdAsync(int doctorId)
        {
            return await _appointmentRepository.GetAppointmentsByDoctorIdAsync(doctorId);
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            return await _appointmentRepository.GetAppointmentByIdAsync(id);
        }

        public async Task<Appointment> CreateAppointmentAsync(Appointment appointment)
        {
            // Verificar se o médico está disponível
            var isAvailable = await IsDoctorAvailableAsync(appointment.DoctorId, appointment.AppointmentDate, appointment.AppointmentTime);
            if (!isAvailable)
            {
                throw new InvalidOperationException("Médico não está disponível neste horário.");
            }

            return await _appointmentRepository.CreateAppointmentAsync(appointment);
        }

        public async Task<Appointment> UpdateAppointmentAsync(Appointment appointment)
        {
            return await _appointmentRepository.UpdateAppointmentAsync(appointment);
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            return await _appointmentRepository.DeleteAppointmentAsync(id);
        }

        public async Task<bool> IsDoctorAvailableAsync(int doctorId, DateTime appointmentDate, TimeSpan appointmentTime)
        {
            var doctor = await _doctorRepository.GetDoctorByIdAsync(doctorId);
            if (doctor == null || !doctor.IsAvailable)
            {
                return false;
            }

            // Verificar se já existe consulta no mesmo horário
            var existingAppointments = await _appointmentRepository.GetAppointmentsByDoctorIdAsync(doctorId);
            var conflictingAppointment = existingAppointments.FirstOrDefault(a => 
                a.AppointmentDate.Date == appointmentDate.Date && 
                a.AppointmentTime == appointmentTime &&
                a.Status != "cancelled");

            return conflictingAppointment == null;
        }
    }
}
