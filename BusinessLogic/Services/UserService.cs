using InvoiceManagement.Domain.Entities;
using InvoiceManagement.DataAccess.Repositories;
using InvoiceManagement.Models;

namespace InvoiceManagement.BusinessLogic.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // استرجاع جميع المستخدمين
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _userRepository.GetAllUsers();
        }

        // استرجاع مستخدم معين حسب ID
        public async Task<User> GetUserById(int id)
        {
            return await _userRepository.GetUserById(id);
        }

        // إضافة مستخدم جديد
        public async Task AddUser(User user)
        {
            await _userRepository.AddUser(user);
        }

        // تحديث بيانات مستخدم
        public async Task UpdateUser(User user)
        {
            await _userRepository.UpdateUser(user);
        }

        // حذف مستخدم
        public async Task DeleteUser(int id)
        {
            await _userRepository.DeleteUser(id);
        }
    }

}