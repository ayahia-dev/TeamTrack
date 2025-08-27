using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamTrack.Application.Projects;

namespace TeamTrack.Domain.Projects
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetFilteredProjectsAsync(ProjectFilter filter);
        Task<int> CountFilteredProjectsAsync(ProjectFilter filter);
        Task AddAsync(Project project);
        Task<Project?> GetByIdAsync(Guid id);
        Task UpdateAsync(Project project);
        Task<bool> HasTasksAsync(Guid projectId);
        Task DeleteAsync(Project project);
    }
}
