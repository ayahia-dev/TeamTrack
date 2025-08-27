using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TeamTrack.Domain.Tasks;
using TeamTrack.Infrastructure.Database;
using TeamTrack.Infrastructure.Repository;

namespace TeamTrack.Infrastructure.Tasks
{
    public class EFTaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        private readonly IGenericRepository<ProjectTask> _genericRepo;

        public EFTaskRepository(AppDbContext context, IGenericRepository<ProjectTask> genericRepo)
        {
            _context = context;
            _genericRepo = genericRepo;
        }

        public async Task AddAsync(ProjectTask task)
        {
            await _genericRepo.AddAsync(task);
        }

        public async Task<ProjectTask?> GetByIdAsync(Guid taskId)
        {
            return await _context.Tasks
                .Include(t => t.AssignedUser)
                .FirstOrDefaultAsync(t => t.Id == taskId);
        }

        public async Task<List<ProjectTask>> GetFilteredTasksAsync(TaskFilter filter, int page, int pageSize)
        {
            var query = _context.Tasks
                .Include(t => t.AssignedUser)
                .Where(t => t.ProjectId == filter.ProjectId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Title))
                query = query.Where(t => t.Title.Contains(filter.Title));

            if (filter.AssignedUserId.HasValue)
                query = query.Where(t => t.AssignedUserId == filter.AssignedUserId.Value);

            return await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountFilteredTasksAsync(TaskFilter filter)
        {
            var query = _context.Tasks
                .Where(t => t.ProjectId == filter.ProjectId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Title))
                query = query.Where(t => t.Title.Contains(filter.Title));

            if (filter.AssignedUserId.HasValue)
                query = query.Where(t => t.AssignedUserId == filter.AssignedUserId.Value);

            return await query.CountAsync();
        }

        public async Task<List<ProjectTask>> GetByProjectIdAsync(Guid projectId)
        {
            return await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();
        }

        public Task UpdateAsync(ProjectTask task)
        {
            _genericRepo.Update(task);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(ProjectTask task)
        {
            _genericRepo.Delete(task);
            return Task.CompletedTask;
        }
    }
}