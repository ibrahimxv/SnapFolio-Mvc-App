namespace SnapFolio.Application.DTOs;

public record ContactMessageCreateDto(
    string Name,
    string Email,
    string Subject,
    string Message);

