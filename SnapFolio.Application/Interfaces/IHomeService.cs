using SnapFolio.Application.DTOs;

namespace SnapFolio.Application.Interfaces;

public interface IHomeService
{
    Task<HomeDataDto> GetHomeDataAsync(CancellationToken cancellationToken = default);
    Task<ProfileDto?> GetHeaderProfileAsync(CancellationToken cancellationToken = default);
    Task<ProjectDto?> GetProjectByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceDto?> GetServiceByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

