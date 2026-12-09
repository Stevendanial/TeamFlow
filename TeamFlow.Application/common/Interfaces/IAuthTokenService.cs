using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamFlow.Application.common.Interfaces
{
    internal interface IAuthTokenService
    {
        Task<string> GenerateAccessTokenAsync(
       Guid userId,
       string email,
       CancellationToken cancellationToken = default);
    }
}
