using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Projects
{
    public class ProjectListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ProjectManagerName { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = default!;
    }
}
