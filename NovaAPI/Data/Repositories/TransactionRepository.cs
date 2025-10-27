using Microsoft.EntityFrameworkCore;
using NovaAPI.Data.Context;
using NovaAPI.Entities;
using NovaAPI.Interfaces.IRepositories;

namespace NovaAPI.Data.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly DataContext _context;

        public TransactionRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transaction>> GetAllTransactionsAsync()
        {
            return await _context.Transactions
                .Include(t => t.Clinic)
                .Include(t => t.Appointment)
                .Include(t => t.Patient)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByClinicIdAsync(int clinicId)
        {
            return await _context.Transactions
                .Where(t => t.ClinicId == clinicId)
                .Include(t => t.Clinic)
                .Include(t => t.Appointment)
                .Include(t => t.Patient)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByAppointmentIdAsync(int appointmentId)
        {
            return await _context.Transactions
                .Where(t => t.AppointmentId == appointmentId)
                .Include(t => t.Clinic)
                .Include(t => t.Appointment)
                .Include(t => t.Patient)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByPatientIdAsync(int patientId)
        {
            return await _context.Transactions
                .Where(t => t.PatientId == patientId)
                .Include(t => t.Clinic)
                .Include(t => t.Appointment)
                .Include(t => t.Patient)
                .ToListAsync();
        }

        public async Task<Transaction?> GetTransactionByIdAsync(int id)
        {
            return await _context.Transactions
                .Include(t => t.Clinic)
                .Include(t => t.Appointment)
                .Include(t => t.Patient)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        public async Task<Transaction> UpdateTransactionAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        public async Task<bool> DeleteTransactionAsync(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null) return false;

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
