using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using TeamTrack.Application.Projects;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Projects;

namespace TeamTrack.Application.Projects
{
    public class AddProjectCommandHandler : IRequestHandler<AddProjectCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AddProjectCommandHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Guid> Handle(AddProjectCommand request, CancellationToken cancellationToken)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                throw new UnauthorizedAccessException("User ID not found in token.");

            var projectManagerId = Guid.Parse(userIdClaim.Value);

            var project = new Project
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                ProjectManagerId = projectManagerId,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return project.Id;
        }
    }
}