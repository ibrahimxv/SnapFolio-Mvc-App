using SnapFolio.Domain.Entities;

namespace SnapFolio.Domain.Interfaces;

public interface IProfileRepository : IGenericRepository<Profile>
{
    Task<Profile?> GetPrimaryWithSocialLinksAsync(CancellationToken cancellationToken = default);
}

