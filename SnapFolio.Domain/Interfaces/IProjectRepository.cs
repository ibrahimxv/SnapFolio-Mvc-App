using SnapFolio.Domain.Entities;

namespace SnapFolio.Domain.Interfaces;

public interface IProjectRepository : IGenericRepository<Project>
{
    Task<IReadOnlyList<Project>> GetAllWithCategoryAsync(CancellationToken cancellationToken = default);
    Task<Project?> GetByIdWithCategoryAsync(Guid id, CancellationToken cancellationToken = default);
}

