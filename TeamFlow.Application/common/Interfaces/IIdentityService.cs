using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Application.Features.Authentication.DtOs;

namespace TeamFlow.Application.common.Interfaces
{
    //- IAuthService: مسؤول عن Login وRegister وLogout وToken Workflow.
    //IIdentityService: مسؤول عن إدارة حسابات المستخدمين والتحقق من بياناتهم.
    public interface IIdentityService
    {
        // Creates a new user account using the provided registration data.
        Task<UserResponse> CreateUserAsync(
            RegisterRequest request,
            CancellationToken cancellationToken = default);

        // Validates the user's email and password.
        Task<bool> ValidateCredentialsAsync(
            string email,
            string password,
            CancellationToken cancellationToken = default);

        // Checks whether an email address is already registered.
        Task<bool> EmailExistsAsync(
            string email,
            CancellationToken cancellationToken = default);

        // Returns the user's public information using their unique identifier.
        Task<UserResponse?> GetUserByIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
