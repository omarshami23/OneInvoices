using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;
using Microsoft.EntityFrameworkCore;
using InvoiceManagement.DataAccess.Repositories;

namespace InvoiceManagement.BusinessLogic.Services
{
    public class InvoiceItemService : IInvoiceItemService
    {
        private readonly IInvoiceItemRepository _invoiceItemRepository;


        public InvoiceItemService(IInvoiceItemRepository invoiceItemRepository)
        {
            _invoiceItemRepository = invoiceItemRepository;
        }

        // استرجاع جميع بنود الفاتورة
        public async Task<IEnumerable<InvoiceItem>> GetAllInvoiceItems()
        {
            return await _invoiceItemRepository.GetAllInvoiceItems();
        }

        // استرجاع بند فاتورة معين حسب ID
        public async Task<InvoiceItem> GetInvoiceItemById(int id)
        {
            return await _invoiceItemRepository.GetInvoiceItemById(id);
        }

        // إضافة بند فاتورة جديد
        public async Task AddInvoiceItem(InvoiceItem invoiceItem)
        {
            await _invoiceItemRepository.AddInvoiceItem(invoiceItem);
        }

        // تحديث بيانات بند فاتورة
        public async Task UpdateInvoiceItem(InvoiceItem invoiceItem)
        {
            await _invoiceItemRepository.UpdateInvoiceItem(invoiceItem);
        }

        // حذف بند فاتورة
        public async Task DeleteInvoiceItem(int id)
        {
            await _invoiceItemRepository.DeleteInvoiceItem(id);
        }
    }
}