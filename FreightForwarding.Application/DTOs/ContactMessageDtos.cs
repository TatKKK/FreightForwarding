namespace FreightForwarding.Application.DTOs;

public record ContactMessageCreateRequestDto(
    string FullName,
    string? CompanyName,
    string Email,
    string? Phone,
    string? Subject,
    string Message
);

public record ContactMessageCreateResponseDto(
    int Id,
    string FullName,
    string Email,
    string Message,
    DateTime CreatedAtUtc
);
