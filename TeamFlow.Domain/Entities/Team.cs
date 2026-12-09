using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;

namespace TeamFlow.Domain.Entities
{
    public  class Team:BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Guid CreatedByUserId { get; set; }

        public ICollection<TeamMember> members { get; set; }
            = new List<TeamMember>();
    }
}
