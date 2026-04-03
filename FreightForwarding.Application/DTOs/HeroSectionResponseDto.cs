namespace FreightForwarding.Application.DTOs;

public record HeroSectionResponseDto(
    int Id,
    string Title,
    string Subtitle,
    string BackgroundImageUrl,
    string PrimaryButtonText,
    string PrimaryButtonLink,
    string SecondaryButtonText,
    string SecondaryButtonLink,
    DateTime UpdatedAtUtc
);
