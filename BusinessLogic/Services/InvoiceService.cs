using InvoiceManagement.DataAccess.Repositories;
using InvoiceManagement.Domain.Entities; 
using InvoiceManagement.Models;

namespace InvoiceManagement.Models
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;

        public InvoiceService(IInvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        public async Task<IEnumerable<Invoice>> GetAllInvoices()
        {
            return await _invoiceRepository.GetAllInvoices();
        }

        public async Task<Invoice> GetInvoiceById(int id)
        {
            return await _invoiceRepository.GetInvoiceById(id);
        }

        public async Task AddInvoice(Invoice invoice)
        {
            await _invoiceRepository.AddInvoice(invoice);
        }

        public async Task UpdateInvoice(Invoice invoice)
        {
            await _invoiceRepository.UpdateInvoice(invoice);
        }

        public async Task DeleteInvoice(int id)
        {
            await _invoiceRepository.DeleteInvoice(id);
        }
    }
}
