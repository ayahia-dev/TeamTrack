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
    public class GetTasksListHandler : IRequestHandler<GetTasksListQuery, List<TaskListDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTasksListHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TaskListDto>> Handle(GetTasksListQuery request, CancellationToken cancellationToken)
        {
            var tasks = await _unitOfWork.Tasks.GetFilteredTasksAsync(request.Filter, request.Page, request.PageSize);

            return tasks.Select(t => new TaskListDto
            {
                Id = t.Id,
                Title = t.Title,
                AssignedUserName = t.AssignedUser?.UserName ?? "N/A",
                StartDate = t.StartDate,
                FinishDate = t.FinishDate,
                PercentComplete = t.PercentComplete
            }).ToList();
        }
    }
}
