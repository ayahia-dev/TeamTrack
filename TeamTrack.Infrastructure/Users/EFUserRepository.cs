using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TeamTrack.Domain.Users;
using TeamTrack.Infrastructure.Database;
using TeamTrack.Infrastructure.Repository;

namespace TeamTrack.Infrastructure.Users
{

    public class EFUserRepository : IUserRepository
    {
        private readonly IGenericRepository<User> _genericRepo;
        private readonly AppDbContext _context;

        public EFUserRepository(AppDbContext context, IGenericRepository<User> genericRepo)
        {
            _context = context;
            _genericRepo = genericRepo;
        }

        public async Task AddAsync(User user)
        {
            await _genericRepo.AddAsync(user);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email.Value == email);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                .OrderByDescending(u => u.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<User>> GetUsersAsync(string? name, DateTime? from, DateTime? to, int page, int pageSize)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(u => u.UserName.Contains(name));

            if (from.HasValue)
                query = query.Where(u => u.CreatedDate >= from.Value);

            if (to.HasValue)
                query = query.Where(u => u.CreatedDate <= to.Value);

            return await query
                .OrderByDescending(u => u.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountAsync(string? name, DateTime? createdFrom, DateTime? createdTo)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(u => u.UserName.Contains(name));

            if (createdFrom.HasValue)
                query = query.Where(u => u.CreatedDate >= createdFrom.Value);

            if (createdTo.HasValue)
                query = query.Where(u => u.CreatedDate <= createdTo.Value);

            return await query.CountAsync();
        }

        public Task UpdateAsync(User user)
        {
            _genericRepo.Update(user);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(User user)
        {
            _genericRepo.Delete(user);
            return Task.CompletedTask;
        }
    }
}