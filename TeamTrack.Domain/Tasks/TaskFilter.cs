using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Domain.Tasks
{
    public class TaskFilter
    {
        public string? Title { get; set; }
        public Guid? AssignedUserId { get; set; }
        public Guid ProjectId { get; set; } 
    }
}
