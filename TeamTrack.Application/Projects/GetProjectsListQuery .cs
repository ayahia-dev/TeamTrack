using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TeamTrack.Domain.Projects;

namespace TeamTrack.Application.Projects
{
    public class GetProjectsListQuery : IRequest<PaginatedResult<ProjectListDto>>
    {
        public string? Name { get; set; }
        public ProjectStatus? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
