using InvoiceManagement.DataAccess.Repositories;
using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;

namespace InvoiceManagement.BusinessLogic.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        

        // استرجاع جميع العملاء
        public async Task<IEnumerable<Customer>> GetAllCustomer()
        {
            return await _customerRepository.GetAllCustomer();
        }

        // استرجاع عميل معين حسب ID
        public async Task<Customer> GetCustomerById(int id)
        {
            return await _customerRepository.GetCustomerById(id);
        }

        // إضافة عميل جديد
        public async Task AddCustomer(Customer customer)
        {
            await _customerRepository.AddCustomer(customer);
        }

        // تحديث بيانات عميل
        public async Task UpdateCustomer(Customer customer)
        {
            await _customerRepository.UpdateCustomer(customer);
        }

        // حذف عميل
        public async Task DeleteCustomer(int id)
        {
            await _customerRepository.DeleteCustomer(id);
        }
    }
}
