using SnapFolio.Application.DTOs;

namespace SnapFolio.Application.Interfaces;

public interface IContactService
{
    Task SendMessageAsync(ContactMessageCreateDto dto, CancellationToken cancellationToken = default);
}

