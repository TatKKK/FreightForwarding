namespace FreightForwarding.Application.DTOs;

public record ServiceListItemResponseDto(
    int Id,
    string Title,
    string Slug,
    string ShortDescription,
    string IconName,
    int SortOrder
);

public record ServiceDetailResponseDto(
    int Id,
    string Title,
    string Slug,
    string ShortDescription,
    string FullDescription,
    string IconName,
    int SortOrder,
    DateTime UpdatedAtUtc
);

public record ServiceRequestDto(
    string Title,
    string Slug,
    string ShortDescription,
    string FullDescription,
    string IconName,
    int SortOrder,
    bool IsActive
);
