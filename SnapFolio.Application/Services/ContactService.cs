using SnapFolio.Application.DTOs;
using SnapFolio.Application.Interfaces;
using SnapFolio.Domain.Entities;
using SnapFolio.Domain.Interfaces;

namespace SnapFolio.Application.Services;

public class ContactService : IContactService
{
    private readonly IUnitOfWork _unitOfWork;

    public ContactService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task SendMessageAsync(ContactMessageCreateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new ContactMessage
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            Subject = dto.Subject.Trim(),
            Message = dto.Message.Trim(),
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        await _unitOfWork.ContactMessages.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

