using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;
using TeamFlow.Domain.Enum;

namespace TeamFlow.Domain.Entities
{
    public class TeamMember:BaseEntity
    {
        public Guid TeamId { get; set; }

        public Guid UserId { get; set; }

        public TeamMemberRole Role { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public Team Team { get; set; } = null!;
    }
}
