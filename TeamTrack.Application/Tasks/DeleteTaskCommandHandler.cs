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
using TeamTrack.Domain.Users;

namespace TeamTrack.Application.Tasks
{
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public DeleteTaskCommandHandler(
            IUnitOfWork unitOfWork,
            IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }

        public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(request.TaskId);
            if (task == null)
                return Result.Failure("Task not found");

            await _unitOfWork.Tasks.DeleteAsync(task);
            await _unitOfWork.SaveChangesAsync(); // ✅ حفظ الحذف

            var assignee = await _unitOfWork.Users.GetByIdAsync(task.AssignedUserId);
            var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId);

            if (assignee != null)
            {
                await _emailService.SendAsync(
                    assignee.Email.Value,
                    "Task Deleted",
                    $"Task '{task.Title}' assigned to you has been deleted from project '{project?.Name}'."
                );
            }

            if (project?.ProjectManager != null)
            {
                await _emailService.SendAsync(
                    project.ProjectManager.Email.Value,
                    "Task Deleted",
                    $"Task '{task.Title}' under project '{project.Name}' has been deleted."
                );
            }

            return Result.Success();
        }
    }
}