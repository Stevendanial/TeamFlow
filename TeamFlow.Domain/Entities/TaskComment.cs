using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;

namespace TeamFlow.Domain.Entities
{
    public class TaskComment: BaseEntity
    {
        public string Content { get; set; } = string.Empty;

        public Guid TaskItemId { get; set; }

        public Guid UserId { get; set; }

        public TaskItem TaskItem { get; set; } = null!;
    }
}
