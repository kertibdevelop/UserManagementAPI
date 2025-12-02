using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserRepository : IUserRepository
    {
        private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "users.json");
        private readonly object _lock = new object();

        private List<User> Load()
        {
            lock (_lock)
            {
                if (!File.Exists(_filePath)) return new List<User>();
                var json = File.ReadAllText(_filePath);
                try
                {
                    return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                }
                catch
                {
                    return new List<User>();
                }
            }
        }

        private void Save(List<User> users)
        {
            lock (_lock)
            {
                var json = JsonSerializer.Serialize(users);
                File.WriteAllText(_filePath, json);
            }
        }

        public Task<User> CreateAsync(User user)
        {
            var users = Load();
            //if (user.Id == Guid.Empty) user.Id = Guid.NewGuid();
            users.Add(user);
            Save(users);
            return Task.FromResult(user);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            var users = Load();
            var existing = users.FirstOrDefault(u => u.Id.ToString() == id.ToString());
            if (existing == null) return Task.FromResult(false);
            users.Remove(existing);
            Save(users);
            return Task.FromResult(true);
        }

        public Task<IEnumerable<User>> GetAllAsync()
        {
            var users = Load();
            return Task.FromResult<IEnumerable<User>>(users);
        }

        public Task<User?> GetByIdAsync(Guid id)
        {
            var users = Load();
            var user = users.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(user);
        }

        public Task<bool> UpdateAsync(Guid id,User user)
        {
            var users = Load();
            var idx = users.FindIndex(u => u.Id.ToString() == id.ToString());
            Console.WriteLine("Found index:"+idx);
            if (idx == -1) return Task.FromResult(false);
            // Preserve CreatedAt
            users[idx].FirstName = user.FirstName ?? users[idx].FirstName;
            users[idx].LastName = user.LastName ?? users[idx].LastName;
            users[idx].Email = user.Email ?? users[idx].Email;  
            Console.WriteLine("Updated user:"+users[idx].ToString());
            Save(users);
            return Task.FromResult(true);
        }

        public Task<int> GetCountAsync(){
            var users = Load();
            return Task.FromResult(users.Count);
        }

        public Task<bool> IsEmailUniqueAsync(string email){
            var users = Load();
            var exists = users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(!exists);
        }

        public Task<bool> IsEmailValidAsync(string email){
            // Simple email validation
            var isValid = email.Contains("@") && email.Contains(".");
            return Task.FromResult(isValid);
        }

        public Task<bool> IsIdValidAsync(Guid id){
            var users = Load();
            var exists = users.Any(u => u.Id.ToString() == id.ToString());
            return Task.FromResult(exists);
        }

    }
}
