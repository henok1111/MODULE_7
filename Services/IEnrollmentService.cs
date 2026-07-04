using TmsApi.Dtos;

namespace TmsApi.Services;

public interface IEnrollmentService
{
    // Get one enrollment by its Id inside a specific course
    Task<EnrollmentResponseDto?> GetByIdAsync(
        int courseId, int id, CancellationToken ct);

    // Enroll a student into a course
    Task<EnrollmentResponseDto> CreateAsync(
        int courseId, EnrollStudentRequest request, CancellationToken ct);
}