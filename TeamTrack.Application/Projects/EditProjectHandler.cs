using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TeamTrack.Application.Identity;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Projects;

namespace TeamTrack.Application.Projects
{
    public class EditProjectHandler : IRequestHandler<EditProjectCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public EditProjectHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(EditProjectCommand request, CancellationToken cancellationToken)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(request.Id);
            if (project == null)
                return false;

            if (_currentUser.UserId != project.ProjectManagerId)
                return false;

            project.UpdateName(request.Name);
            project.UpdateDescription(request.Description);

            if (_currentUser.UserId != project.ProjectManagerId)
            {
                project.UpdateManager(request.ProjectManagerId);
            }

            if (Enum.TryParse<ProjectStatus>(request.Status, true, out var parsedStatus))
            {
                project.UpdateStatus(parsedStatus);
            }

            await _unitOfWork.Projects.UpdateAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}