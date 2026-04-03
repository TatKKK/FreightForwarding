using FreightForwarding.Application.DTOs;

namespace FreightForwarding.Application.Interfaces;

public interface ITrainingCourseService
{
    Task<IReadOnlyList<TrainingCourseListItemResponseDto>> GetCoursesAsync(CancellationToken cancellationToken = default);
    Task<TrainingCourseDetailResponseDto?> GetCourseByIdAsync(int id, CancellationToken cancellationToken = default);
}
