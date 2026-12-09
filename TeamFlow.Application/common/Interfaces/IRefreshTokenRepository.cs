using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.Entities;

namespace TeamFlow.Application.common.Interfaces
{
    public interface IRefreshTokenRepository
    {
        /// <summary>
        /// Defines database operations for managing refresh tokens.
        /// The actual database implementation belongs to Infrastructure.
        /// </summary>


        // Finds a refresh token using its SHA-256 hash.
        Task<RefreshToken?> GetByHashAsync(
            string tokenHash,
            CancellationToken cancellationToken = default);

        // Adds a newly generated refresh token hash to the database.
        Task AddAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken = default);

        // Updates an existing refresh token, for example when revoked.
        void Update(RefreshToken refreshToken);

        // Revokes all active refresh tokens belonging to a specific user.
        Task RevokeAllByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
