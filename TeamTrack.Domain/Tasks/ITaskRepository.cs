using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Domain.Tasks
{
    public interface ITaskRepository
    {
        Task<List<ProjectTask>> GetFilteredTasksAsync(TaskFilter filter, int page, int pageSize);
        Task<int> CountFilteredTasksAsync(TaskFilter filter);
        Task AddAsync(ProjectTask task);
        Task<ProjectTask?> GetByIdAsync(Guid taskId);
        Task UpdateAsync(ProjectTask task);
        Task<List<ProjectTask>> GetByProjectIdAsync(Guid projectId);
        Task DeleteAsync(ProjectTask task);
    }
}
