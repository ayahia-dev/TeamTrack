using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Tasks;

namespace TeamTrack.Application.Tasks
{
    public class AddTaskCommandHandler : IRequestHandler<AddTaskCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddTaskCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(AddTaskCommand request, CancellationToken cancellationToken)
        {
            if (request.FinishDate <= request.StartDate)
                throw new ArgumentException("Finish date must be after start date.");

            var task = new ProjectTask(
                request.Title,
                request.AssignedUserId,
                request.ProjectId,
                request.StartDate,
                request.FinishDate,
                request.Description
            );

            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync(); 

            return task.Id;
        }
    }
}