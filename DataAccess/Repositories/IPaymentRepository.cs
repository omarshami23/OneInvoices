using InvoiceManagement.BusinessLogic.Services;
using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;

namespace InvoiceManagement.BusinessLogic.Services
{
    public interface IPaymentRepository
    {
        Task<List<Payment>> GetAllPayments();  
        Task<Payment> GetPaymentById(int id);  
        Task AddPayment(Payment payment);   
        Task UpdatePayment(Payment payment);   
        Task DeletePayment(int id);          
    }
}
