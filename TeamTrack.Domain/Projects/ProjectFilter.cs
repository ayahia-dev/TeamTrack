using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamTrack.Domain.Projects;

namespace TeamTrack.Application.Projects
{
    public class ProjectFilter
    {
        public string? Name { get; set; }
        public ProjectStatus? Status { get; set; }
        public Guid CurrentUserId { get; set; } // من JWT
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
