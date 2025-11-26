using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;

namespace InvoiceManagement.BusinessLogic.Services
{
    public interface IInvoiceItemRepository
    {
        Task<IEnumerable<InvoiceItem>> GetAllInvoiceItems();
        Task<InvoiceItem> GetInvoiceItemById(int id);
        Task AddInvoiceItem(InvoiceItem invoiceItem);
        Task UpdateInvoiceItem(InvoiceItem invoiceItem);
        Task DeleteInvoiceItem(int id);
    }
}