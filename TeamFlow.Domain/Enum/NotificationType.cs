using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamFlow.Domain.Enum
{
    public enum NotificationType
    {
        NTaskAssigned = 1,
        TaskUpdated = 2,
        TaskCommented = 3,
        ProjectInvitation = 4,
        TeamInvitation = 5,
        DeadlineReminder = 6
    }
}
