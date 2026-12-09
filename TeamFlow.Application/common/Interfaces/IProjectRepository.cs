using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamFlow.Domain.Entities;

namespace TeamFlow.Application.common.Interfaces
{
    public interface IProjectRepository
    {
        Task<Project?> GetByIdAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

        Task AddAsync(
            Project project,
            CancellationToken cancellationToken = default);

        void Remove(Project project);
    }
}
