using Microsoft.AspNetCore.Mvc;
using NovaAPI.Entities;
using NovaAPI.Interfaces.IServices;

namespace NovaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTransactions()
        {
            var transactions = await _transactionService.GetAllTransactionsAsync();
            return Ok(transactions);
        }

        [HttpGet("clinic/{clinicId}")]
        public async Task<IActionResult> GetTransactionsByClinicId(int clinicId)
        {
            var transactions = await _transactionService.GetTransactionsByClinicIdAsync(clinicId);
            return Ok(transactions);
        }

        [HttpGet("appointment/{appointmentId}")]
        public async Task<IActionResult> GetTransactionsByAppointmentId(int appointmentId)
        {
            var transactions = await _transactionService.GetTransactionsByAppointmentIdAsync(appointmentId);
            return Ok(transactions);
        }

        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetTransactionsByPatientId(int patientId)
        {
            var transactions = await _transactionService.GetTransactionsByPatientIdAsync(patientId);
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransactionById(int id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null)
                return NotFound();

            return Ok(transaction);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] Transaction transaction)
        {
            try
            {
                var createdTransaction = await _transactionService.CreateTransactionAsync(transaction);
                return CreatedAtAction(nameof(GetTransactionById), new { id = createdTransaction.Id }, createdTransaction);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(int id, [FromBody] Transaction transaction)
        {
            if (id != transaction.Id)
                return BadRequest();

            try
            {
                var updatedTransaction = await _transactionService.UpdateTransactionAsync(transaction);
                return Ok(updatedTransaction);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var result = await _transactionService.DeleteTransactionAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
