using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;

        public TransactionService(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<IEnumerable<Transaction>> GetAllTransactionsAsync()
        {
            return await _transactionRepository.GetAllTransactionsAsync();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByClinicIdAsync(int clinicId)
        {
            return await _transactionRepository.GetTransactionsByClinicIdAsync(clinicId);
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByAppointmentIdAsync(int appointmentId)
        {
            return await _transactionRepository.GetTransactionsByAppointmentIdAsync(appointmentId);
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByPatientIdAsync(int patientId)
        {
            return await _transactionRepository.GetTransactionsByPatientIdAsync(patientId);
        }

        public async Task<Transaction?> GetTransactionByIdAsync(int id)
        {
            return await _transactionRepository.GetTransactionByIdAsync(id);
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            // Validações básicas
            if (transaction.Amount <= 0)
            {
                throw new InvalidOperationException("Valor da transação deve ser maior que zero.");
            }

            if (string.IsNullOrEmpty(transaction.PaymentMethod))
            {
                throw new InvalidOperationException("Método de pagamento é obrigatório.");
            }

            return await _transactionRepository.CreateTransactionAsync(transaction);
        }

        public async Task<Transaction> UpdateTransactionAsync(Transaction transaction)
        {
            return await _transactionRepository.UpdateTransactionAsync(transaction);
        }

        public async Task<bool> DeleteTransactionAsync(int id)
        {
            return await _transactionRepository.DeleteTransactionAsync(id);
        }
    }
}
