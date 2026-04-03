namespace FreightForwarding.Application.DTOs;

public record CompanyProfileResponseDto(
    int Id,
    string CompanyName,
    string Tagline,
    string AboutText,
    string MissionText,
    string VisionText,
    string Phone,
    string Email,
    string Address,
    string WorkingHours,
    string FacebookUrl,
    string LinkedInUrl,
    DateTime UpdatedAtUtc
);
