using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSharpFunctionalExtensions;
using MediatR;

namespace TeamTrack.Application.Tasks
{
    public record DeleteTaskCommand(Guid TaskId) : IRequest<Result>;
    
}
