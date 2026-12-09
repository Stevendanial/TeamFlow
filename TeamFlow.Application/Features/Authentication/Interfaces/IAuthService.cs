using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Application.Features.Authentication.DtOs;

namespace TeamFlow.Application.Features.Authentication.Interfaces
{
    public interface IAuthService
    {
        // RegisterAsync--> create new account
        Task<UserResponse> RegisterAsync(
     RegisterRequest request,
     CancellationToken cancellationToken = default);
        
        // LoginAsync--> login to existing account
        Task<AuthResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default);
        
        // RefreshTokenAsync--> refresh the access token using the refresh token
        Task<AuthResponse> RefreshTokenAsync(
            string refreshToken,
            CancellationToken cancellationToken = default);
        
        // LogoutAsync--> logout the user and invalidate the refresh token
        Task LogoutAsync(
            string refreshToken,
            CancellationToken cancellationToken = default);
    }
}
