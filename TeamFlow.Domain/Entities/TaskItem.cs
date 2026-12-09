using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;
using TeamFlow.Domain.Enum;

namespace TeamFlow.Domain.Entities
{
    public class TaskItem:BaseEntity
    {
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Enum.TaskStatus Status { get; set; } = Enum.TaskStatus.Todo;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public DateTime? DueDate { get; set; }

        public Guid ProjectId { get; set; }

        public Guid CreatedByUserId { get; set; }

        public Guid? AssignedToUserId { get; set; }

        public Project Project { get; set; } = null!;

        public ICollection<TaskComment> Comments { get; set; }
            = new List<TaskComment>();
    }
}
