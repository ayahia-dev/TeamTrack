using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamTrack.Domain.Projects;
using TeamTrack.Domain.Tasks;
using TeamTrack.Domain.Users;

namespace TeamTrack.Domain.Identity
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IProjectRepository Projects { get; }
        ITaskRepository Tasks { get; }

        Task<int> SaveChangesAsync();
    }
}
