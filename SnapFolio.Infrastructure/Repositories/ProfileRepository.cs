using Microsoft.EntityFrameworkCore;
using SnapFolio.Domain.Entities;
using SnapFolio.Domain.Interfaces;
using SnapFolio.Infrastructure.Persistence;

namespace SnapFolio.Infrastructure.Repositories;

public class ProfileRepository : GenericRepository<Profile>, IProfileRepository
{
    public ProfileRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Profile?> GetPrimaryWithSocialLinksAsync(CancellationToken cancellationToken = default)
        => await DbSet
            .AsNoTracking()
            .Include(x => x.SocialLinks)
            .FirstOrDefaultAsync(cancellationToken);
}

