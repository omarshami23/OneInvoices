using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;

namespace InvoiceManagement.BusinessLogic.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllCustomer();
        Task<Customer> GetCustomerById(int id);
        Task AddCustomer(Customer customer);
        Task UpdateCustomer(Customer customer);
        Task DeleteCustomer(int id);
    }
}
