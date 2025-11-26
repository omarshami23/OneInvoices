using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;

namespace InvoiceManagement.DataAccess.Repositories{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsers();
        Task<User> GetUserById(int id);
        Task AddUser(User user);
        Task UpdateUser(User user);
        Task DeleteUser(int id);
    }
}
