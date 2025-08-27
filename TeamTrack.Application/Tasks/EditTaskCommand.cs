using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using CSharpFunctionalExtensions;

namespace TeamTrack.Application.Tasks
{
    public class EditTaskCommand : IRequest<Result>
    {
        public Guid TaskId { get; set; }
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public Guid AssignedUserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public int PercentComplete { get; set; }
    }
}