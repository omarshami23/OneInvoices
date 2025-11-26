using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManagement.BusinessLogic.Services
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ManagementDbContext _context;

        public PaymentRepository(ManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<Payment>> GetAllPayments()  
        {
            return await _context.Payments.ToListAsync();
        }

        public async Task<Payment> GetPaymentById(int id)  
        {
            return await _context.Payments.FindAsync(id);
        }

        public async Task AddPayment(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePayment(Payment payment)
        {
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePayment(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }
        }
    }
}
