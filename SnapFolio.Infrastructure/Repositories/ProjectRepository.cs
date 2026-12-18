using Microsoft.EntityFrameworkCore;
using SnapFolio.Domain.Entities;
using SnapFolio.Domain.Interfaces;
using SnapFolio.Infrastructure.Persistence;

namespace SnapFolio.Infrastructure.Repositories;

public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Project>> GetAllWithCategoryAsync(CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .Include(x => x.ProjectCategory)
            .ToListAsync(cancellationToken);

    public async Task<Project?> GetByIdWithCategoryAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .Include(x => x.ProjectCategory)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}

