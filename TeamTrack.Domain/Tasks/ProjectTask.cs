using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamTrack.Domain.Projects;
using TeamTrack.Domain.Users;

namespace TeamTrack.Domain.Tasks
{
    public class ProjectTask
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = null!;
        public string? Description { get; private set; }
        public Guid AssignedUserId { get; private set; }
        public Guid ProjectId { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime FinishDate { get; private set; }
        public int PercentComplete { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public bool IsEditable { get; private set; } = true;

        public User? AssignedUser { get; private set; }
        public Project? Project { get; private set; }

        public ProjectTask(string title, Guid assignedUserId, Guid projectId,
                           DateTime startDate, DateTime finishDate, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required");
            if (finishDate <= startDate) throw new ArgumentException("Finish date must be after start date");

            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            AssignedUserId = assignedUserId;
            ProjectId = projectId;
            StartDate = startDate;
            FinishDate = finishDate;
            PercentComplete = 0;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateTitle(string title)
        {
            if (!IsEditable) throw new InvalidOperationException("Task is not editable.");
            Title = title;
        }

        public void UpdateDescription(string? description)
        {
            if (!IsEditable) throw new InvalidOperationException("Task is not editable.");
            Description = description;
        }

        public void UpdateDates(DateTime start, DateTime finish)
        {
            if (!IsEditable) throw new InvalidOperationException("Task is not editable.");
            if (finish <= start) throw new ArgumentException("Finish date must be after start date.");
            StartDate = start;
            FinishDate = finish;
        }

        public void UpdateAssignedUser(Guid userId)
        {
            if (!IsEditable) throw new InvalidOperationException("Task is not editable.");
            AssignedUserId = userId;
        }

        public void UpdatePercentComplete(int percent)
        {
            if (!IsEditable) throw new InvalidOperationException("Task is not editable.");
            if (percent < 0 || percent > 100) throw new ArgumentOutOfRangeException("percent", "Must be between 0 and 100.");
            PercentComplete = percent;
        }
        public void Update(
        string title,
        string? description,
        Guid assignedUserId,
        DateTime startDate,
        DateTime finishDate,
        int percentComplete)
            {
                if (!IsEditable)
                    throw new InvalidOperationException("Task is not editable.");

                UpdateTitle(title);
                UpdateDescription(description);
                UpdateDates(startDate, finishDate);
                UpdateAssignedUser(assignedUserId);
                UpdatePercentComplete(percentComplete);
            }

        public void DisableEditing() => IsEditable = false;
        public void EnableEditing() => IsEditable = true;
    }
}
