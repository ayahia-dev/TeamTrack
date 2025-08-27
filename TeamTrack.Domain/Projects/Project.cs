using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamTrack.Domain.Tasks;
using TeamTrack.Domain.Users;

namespace TeamTrack.Domain.Projects
{
    public class Project
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ? Description { get; set; }
        public Guid ProjectManagerId { get; set; }
        public ProjectStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsEditable { get; private set; } = true;

        public User ProjectManager { get; set; } = default!;
        public ICollection<ProjectTask> Tasks { get; private set; } = new List<ProjectTask>();

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Project name cannot be empty.");

            Name = name;
        }

        public void UpdateDescription(string? description)
        {
            Description = description;
        }

        public void UpdateManager(Guid newManagerId)
        {
            ProjectManagerId = newManagerId;
        }

        public void UpdateStatus(ProjectStatus newStatus)
        {
            if (Status == newStatus) return;

            Status = newStatus;

            if (newStatus == ProjectStatus.Suspended)
            {
                IsEditable = false;

                foreach (var task in Tasks)
                {
                    task.DisableEditing();
                }
            }
            else if (newStatus == ProjectStatus.InProgress)
            {
                IsEditable = true;

                foreach (var task in Tasks)
                {
                    task.EnableEditing();
                }
            }
        }
        public void MarkAsCompleted()
        {
            UpdateStatus(ProjectStatus.Completed);
        }

        public void MarkAsInProgress()
        {
            UpdateStatus(ProjectStatus.InProgress);
        }
    }
}
