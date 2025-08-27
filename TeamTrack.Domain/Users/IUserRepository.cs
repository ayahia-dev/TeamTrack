using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Domain.Users
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByEmailAsync(string email);
        Task<List<User>> GetAllAsync();
        Task<List<User>> GetUsersAsync(string? name, DateTime? from, DateTime? to, int page, int pageSize);
        Task<int> CountAsync(string? name, DateTime? createdFrom, DateTime? createdTo);
        Task<User?> GetByIdAsync(Guid id);
    }
}
