using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;
using TeamFlow.Domain.Enum;

namespace TeamFlow.Domain.Entities
{
    public class Project:BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public Guid TeamId { get; set; }

        public Guid CreatedByUserId { get; set; }

        public Team Team { get; set; } = null!;

        public ICollection<ProjectMember> Members { get; set; }
            = new List<ProjectMember>();

        public ICollection<TaskItem> Tasks { get; set; }
            = new List<TaskItem>();

        public ProjectStatus Status { get; set; }
            = ProjectStatus.Planning;
    }
}
