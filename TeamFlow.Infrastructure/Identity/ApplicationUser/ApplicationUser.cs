using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamFlow.Infrastructure.Identity.ApplicationUser
{
    public class ApplicationUser:IdentityUser<Guid>
    {
        // Stores the user's first name separately from the Identity username.
        public string FirstName { get; set; } = string.Empty;

        // Stores the user's last name for profile and display purposes.
        public string LastName { get; set; } = string.Empty;

        // Stores the UTC date when the account was created.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
