using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
namespace TeamTrack.Application.Projects
{
    public class EditProjectCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Guid ProjectManagerId { get; set; }
        public string Status { get; set; } = null!;
    }
}

