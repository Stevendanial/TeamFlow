using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;

namespace TeamFlow.Domain.Entities
{
    public class AuditLog: BaseEntity
    {
        public Guid UserId { get; set; }

        public string Action { get; set; } = string.Empty;

        public string EntityName { get; set; } = string.Empty;

        public Guid EntityId { get; set; }

        public string? Details { get; set; }

        public string? IpAddress { get; set; }
    }
}
