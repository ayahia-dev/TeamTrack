using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TeamTrack.Application.Projects;
using TeamTrack.Domain.Projects;
using TeamTrack.Infrastructure.Database;
using TeamTrack.Infrastructure.Repository;

namespace TeamTrack.Infrastructure.Projects
{
    public class EFProjectRepository : IProjectRepository
    {
        private readonly IGenericRepository<Project> _genericRepo;
        private readonly AppDbContext _context;

        public EFProjectRepository(AppDbContext context, IGenericRepository<Project> genericRepo)
        {
            _context = context;
            _genericRepo = genericRepo;
        }

        public async Task AddAsync(Project project)
        {
            await _genericRepo.AddAsync(project);
        }

        public async Task<Project?> GetByIdAsync(Guid id)
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .Include(p => p.ProjectManager)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Project>> GetFilteredProjectsAsync(ProjectFilter filter)
        {
            var query = _context.Projects
                .Include(p => p.ProjectManager)
                .Include(p => p.Tasks)
                .AsQueryable();

            query = query.Where(p =>
                p.ProjectManagerId == filter.CurrentUserId ||
                p.Tasks.Any(t => t.AssignedUserId == filter.CurrentUserId)
            );

            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(p => p.Name.Contains(filter.Name));

            if (filter.Status.HasValue)
                query = query.Where(p => p.Status == filter.Status.Value);

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        public async Task<int> CountFilteredProjectsAsync(ProjectFilter filter)
        {
            var query = _context.Projects
                .Include(p => p.Tasks)
                .AsQueryable();

            query = query.Where(p =>
                p.ProjectManagerId == filter.CurrentUserId ||
                p.Tasks.Any(t => t.AssignedUserId == filter.CurrentUserId)
            );

            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(p => p.Name.Contains(filter.Name));

            if (filter.Status.HasValue)
                query = query.Where(p => p.Status == filter.Status.Value);

            return await query.CountAsync();
        }

        public async Task<bool> HasTasksAsync(Guid projectId)
        {
            return await _context.Tasks.AnyAsync(t => t.ProjectId == projectId);
        }
        public Task UpdateAsync(Project project)
        {
            _genericRepo.Update(project);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Project project)
        {
            _genericRepo.Delete(project);
            return Task.CompletedTask;
        }
    }
}