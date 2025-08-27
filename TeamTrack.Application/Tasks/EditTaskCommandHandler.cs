using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpFunctionalExtensions;
using MediatR;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Projects;
using TeamTrack.Domain.Tasks;

namespace TeamTrack.Application.Tasks
{
    public class EditTaskCommandHandler : IRequestHandler<EditTaskCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EditTaskCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(EditTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(request.TaskId);
            if (task is null)
                return Result.Failure("Task not found");

            var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId);
            if (project is null)
                return Result.Failure("Project not found");

            if (project.Status == ProjectStatus.Suspended)
                return Result.Failure("Task editing is not allowed when project is suspended");

            task.Update(
                request.Title,
                request.Description,
                request.AssignedUserId,
                request.StartDate,
                request.FinishDate,
                request.PercentComplete
            );

            
            var allTasks = await _unitOfWork.Tasks.GetByProjectIdAsync(project.Id);
            bool allCompleted = allTasks.All(t => t.PercentComplete == 100);

            if (allCompleted && project.Status != ProjectStatus.Completed)
            {
                project.MarkAsCompleted();
            }
            else if (!allCompleted && project.Status == ProjectStatus.Completed)
            {
                project.MarkAsInProgress();
            }

            await _unitOfWork.SaveChangesAsync(); 

            return Result.Success();
        }
    }
}