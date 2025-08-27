using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TeamTrack.Application.Identity;
using TeamTrack.Application.Projects;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Projects;

namespace TeamTrack.Application.Projects
{
    public class GetProjectsListHandler : IRequestHandler<GetProjectsListQuery, PaginatedResult<ProjectListDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetProjectsListHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<PaginatedResult<ProjectListDto>> Handle(GetProjectsListQuery request, CancellationToken cancellationToken)
        {
            var filter = new ProjectFilter
            {
                Name = request.Name,
                Status = request.Status,
                Page = request.Page,
                PageSize = request.PageSize,
                CurrentUserId = _currentUser.UserId
            };

            var projects = await _unitOfWork.Projects.GetFilteredProjectsAsync(filter);
            var totalCount = await _unitOfWork.Projects.CountFilteredProjectsAsync(filter);

            var result = projects.Select(p => new ProjectListDto
            {
                Id = p.Id,
                Name = p.Name,
                CreatedAt = p.CreatedAt,
                Status = p.Status.ToString(),
                ProjectManagerName = p.ProjectManager?.UserName ?? "N/A"
            }).ToList();

            return new PaginatedResult<ProjectListDto>(result, totalCount);
        }
    }
}