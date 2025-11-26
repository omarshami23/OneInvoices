using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;

namespace InvoiceManagement.BusinessLogic.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        // استرجاع جميع الدفعات
        public async Task<IEnumerable<Payment>> GetAllPayments()
        {
            return await _paymentRepository.GetAllPayments();
        }

        // استرجاع دفعة معينة حسب ID
        public async Task<Payment> GetPaymentById(int id)
        {
            return await _paymentRepository.GetPaymentById(id);
        }

        // إضافة دفعة جديدة
        public async Task AddPayment(Payment payment)
        {
            await _paymentRepository.AddPayment(payment);
        }

        // تحديث بيانات دفعة
        public async Task UpdatePayment(Payment payment)
        {
            await _paymentRepository.UpdatePayment(payment);
        }

        // حذف دفعة
        public async Task DeletePayment(int id)
        {
            await _paymentRepository.DeletePayment(id);
        }
    }
}