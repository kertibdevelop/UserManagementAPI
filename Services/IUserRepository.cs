using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
        Task<bool> UpdateAsync(Guid id,User user);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> IsEmailUniqueAsync(string email);
        Task<bool> IsEmailValidAsync(string email);
        Task<bool> IsIdValidAsync(Guid id);
    }
}
