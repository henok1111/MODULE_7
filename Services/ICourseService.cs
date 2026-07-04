using TmsApi.Dtos;

namespace TmsApi.Services;

public interface ICourseService
{
    // Get one course by its Id
    // Returns null if not found — controller decides what HTTP code to return
    Task<CourseResponseDto?> GetByIdAsync(int id, CancellationToken ct);

    // Create a new course from the request data
    // Returns the created course as a DTO
    Task<CourseResponseDto> CreateAsync(CreateCourseRequest request, CancellationToken ct);

    // Check if a course with this code already exists
    // Used to prevent duplicate codes before hitting the database
    Task<bool> CodeExistsAsync(string code, CancellationToken ct);
}