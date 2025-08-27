using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TeamTrack.Domain.Projects;

namespace TeamTrack.Application.Projects
{
    public class AddProjectCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid ProjectManagerId { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.InProgress;
    }
}
