using NovaAPI.Entities;

namespace NovaAPI.Interfaces.IRepositories
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllTransactionsAsync();
        Task<IEnumerable<Transaction>> GetTransactionsByClinicIdAsync(int clinicId);
        Task<IEnumerable<Transaction>> GetTransactionsByAppointmentIdAsync(int appointmentId);
        Task<IEnumerable<Transaction>> GetTransactionsByPatientIdAsync(int patientId);
        Task<Transaction?> GetTransactionByIdAsync(int id);
        Task<Transaction> CreateTransactionAsync(Transaction transaction);
        Task<Transaction> UpdateTransactionAsync(Transaction transaction);
        Task<bool> DeleteTransactionAsync(int id);
    }
}
