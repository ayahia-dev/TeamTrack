using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TeamTrack.Application.Tasks
{
    public class AddTaskCommand : IRequest<Guid>
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public Guid AssignedUserId { get; set; }
        public Guid ProjectId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
    }
}
