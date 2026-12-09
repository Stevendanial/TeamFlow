using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.Entities;
using TeamFlow.Infrastructure.Identity.ApplicationUser;

namespace TeamFlow.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(
                DbContextOptions<ApplicationDbContext> options)
                : base(options)
        {
            // Passes the database configuration to the Identity DbContext.
        }

        // Represents the RefreshTokens table in the database.
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        /// <summary>
        /// Configures database relationships, indexes, and constraints.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Apply the default ASP.NET Core Identity database configuration.
            base.OnModelCreating(builder);

            // Configure the RefreshToken entity.
            builder.Entity<RefreshToken>(entity =>
            {
                // Create a unique index to prevent duplicate token hashes.
                entity.HasIndex(x => x.TokenHash)
                    .IsUnique();

                // Store the SHA-256 hash as a required 64-character value.
                entity.Property(x => x.TokenHash)
                    .IsRequired()
                    .HasMaxLength(64);

                // Limit the replacement token hash to 64 characters.
                entity.Property(x => x.ReplacedByTokenHash)
                    .HasMaxLength(64);

                // Every refresh token belongs to one Identity user.
                // Deleting a user also deletes their associated refresh tokens.
                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
