using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Projects;
using TeamTrack.Domain.Tasks;
using TeamTrack.Domain.Users;
using TeamTrack.Infrastructure.Database;

namespace TeamTrack.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserRepository Users { get; }
        public IProjectRepository Projects { get; }
        public ITaskRepository Tasks { get; }

        public UnitOfWork(
            AppDbContext context,
            IUserRepository users,
            IProjectRepository projects,
            ITaskRepository tasks)
        {
            _context = context;
            Users = users;
            Projects = projects;
            Tasks = tasks;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}

