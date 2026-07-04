using Microsoft.AspNetCore.Mvc;
using TmsApi.Dtos;
using TmsApi.Services;

namespace TmsApi.Controllers;

[ApiController]
// ↑ Enables automatic model validation
// If CreateCourseRequest fails Data Annotations → automatically returns 400

[Route("api/courses")]
// ↑ Plural noun, no verbs — REST convention
// GET  /api/courses/{id}  → get one course
// POST /api/courses       → create a course
public class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet("{id:int}", Name = nameof(GetCourseById))]
    // ↑ {id:int} = route constraint
    //   /api/courses/5   → matches, id = 5
    //   /api/courses/abc → 404 immediately, never reaches your code
    // Name = nameof(GetCourseById) → names this route for CreatedAtAction
    public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(id, ct);

        return course is not null ? Ok(course) : NotFound();
        // ↑ course found     → 200 OK with CourseResponseDto body
        //   course not found → 404 Not Found
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourse(
        CreateCourseRequest request, CancellationToken ct)
    {
        // Check for duplicate course code BEFORE hitting the database
        // If we let the database catch it → 500 Server Error (ugly)
        // If we check first → 409 Conflict (clean, professional)
        if (await courseService.CodeExistsAsync(request.Code, ct))
        {
            return Conflict(new ProblemDetails
            {
                Title  = "Course code already exists",
                Detail = $"A course with code '{request.Code}' is already registered.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var result = await courseService.CreateAsync(request, ct);

        return CreatedAtAction(
            nameof(GetCourseById),        // ← name of the GET action
            new { id = result.Id },       // ← route values for the Location header
            result);                      // ← response body
        // ↑ Returns 201 Created
        //   Location header: /api/courses/7  (wherever the new course lives)
        //   Body: the CourseResponseDto
    }
}