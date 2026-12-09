using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.common;

namespace TeamFlow.Domain.Entities
{
    public class RefreshToken:BaseEntity
    {
        // The ID of the user who owns this refresh token.
        public Guid UserId { get; set; }

        // Stores the SHA-256 hash of the original refresh token.
        public string TokenHash { get; set; } = string.Empty;

        // Defines when the refresh token expires.
        public DateTime ExpiresAt { get; set; }

        // Null means the token has not been revoked.
        public DateTime? RevokedAt { get; set; }

        // Stores the hash of the replacement token after rotation.
        public string? ReplacedByTokenHash { get; set; }

        // Indicates whether the token is still valid for use.
        public bool IsActive =>
            RevokedAt == null && ExpiresAt > DateTime.UtcNow;
    }
}
