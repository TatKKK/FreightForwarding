namespace FreightForwarding.Application.DTOs;

public record TrainingCourseListItemResponseDto(
    int Id,
    string Title,
    string ShortDescription,
    string Duration,
    string Format,
    decimal Price
);

public record TrainingCourseDetailResponseDto(
    int Id,
    string Title,
    string ShortDescription,
    string FullDescription,
    string Duration,
    string Format,
    decimal Price,
    DateTime UpdatedAtUtc
);

public record TrainingCourseRequestDto(
    string Title,
    string ShortDescription,
    string FullDescription,
    string Duration,
    string Format,
    decimal Price,
    bool IsActive
);
