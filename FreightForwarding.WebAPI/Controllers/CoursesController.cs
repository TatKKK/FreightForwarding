using FreightForwarding.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FreightForwarding.WebAPI.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(ITrainingCourseService trainingCourseService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCourses(CancellationToken cancellationToken)
    {
        var courses = await trainingCourseService.GetCoursesAsync(cancellationToken);
        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCourseById(int id, CancellationToken cancellationToken)
    {
        var course = await trainingCourseService.GetCourseByIdAsync(id, cancellationToken);
        if (course is null)
        {
            return NotFound(new { message = $"Course '{id}' was not found." });
        }

        return Ok(course);
    }
}
