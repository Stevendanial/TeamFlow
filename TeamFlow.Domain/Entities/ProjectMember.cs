using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;

namespace TeamFlow.Domain.Entities
{
    public class ProjectMember: BaseEntity
    {
        public Guid ProjectId { get; set; }

        public Guid UserId { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public Project Project { get; set; } = null!;
    }
}
