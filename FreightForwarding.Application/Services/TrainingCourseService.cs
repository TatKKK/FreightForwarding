using FreightForwarding.Application.DTOs;
using FreightForwarding.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FreightForwarding.Application.Services;

public class TrainingCourseService(
    IAppDbContext dbContext,
    ITenantContext tenantContext) : ITrainingCourseService
{
    public async Task<IReadOnlyList<TrainingCourseListItemResponseDto>> GetCoursesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.TrainingCourses
            .Where(x => x.TenantId == tenantContext.TenantId && x.IsActive)
            .OrderBy(x => x.Title)
            .Select(x => new TrainingCourseListItemResponseDto(
                x.Id,
                x.Title,
                x.ShortDescription,
                x.Duration,
                x.Format,
                x.Price))
            .ToListAsync(cancellationToken);
    }

    public async Task<TrainingCourseDetailResponseDto?> GetCourseByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.TrainingCourses
            .Where(x => x.TenantId == tenantContext.TenantId && x.IsActive && x.Id == id)
            .Select(x => new TrainingCourseDetailResponseDto(
                x.Id,
                x.Title,
                x.ShortDescription,
                x.FullDescription,
                x.Duration,
                x.Format,
                x.Price,
                x.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
