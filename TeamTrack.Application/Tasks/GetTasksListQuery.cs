using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TeamTrack.Domain.Tasks;

namespace TeamTrack.Application.Tasks
{
    public class GetTasksListQuery : IRequest<List<TaskListDto>>
    {
        public TaskFilter Filter { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }

        public GetTasksListQuery(TaskFilter filter, int page, int pageSize)
        {
            Filter = filter;
            Page = page;
            PageSize = pageSize;
        }
    }
}
