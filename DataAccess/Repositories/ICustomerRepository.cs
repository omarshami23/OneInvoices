using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;

namespace InvoiceManagement.DataAccess.Repositories
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllCustomer(); // استرجاع جميع العملاء
        Task<Customer> GetCustomerById(int id);      // استرجاع عميل حسب ID
        Task AddCustomer(Customer customer);         // إضافة عميل جديد
        Task UpdateCustomer(Customer customer);      // تحديث عميل
        Task DeleteCustomer(int id);                 // حذف عميل
    }
}
