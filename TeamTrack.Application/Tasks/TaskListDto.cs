using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Tasks
{
    public class TaskListDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string AssignedUserName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public int PercentComplete { get; set; }
    }
}
