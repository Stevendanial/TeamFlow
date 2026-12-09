using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.Entities;

namespace TeamFlow.Application.common.Interfaces
{
    public  interface ITeamRepository
    {
        Task<Team?> GetByIdAsync(
        Guid teamId,
        CancellationToken cancellationToken = default);

        Task<bool> ExistsByNameAsync(
            string name,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            Team team,
            CancellationToken cancellationToken = default);

        void Remove(Team team);
    }
}
