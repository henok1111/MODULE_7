namespace TmsApi.Dtos;

// record = immutable value container — perfect for DTOs
// The client receives ONLY these 5 fields — nothing else
// No Enrollments array (no circular reference crash)
// No IsDeleted (no internal data leak)
// No navigation properties
public record CourseResponseDto(
    int Id,
    string Code,
    string Title,
    int MaxCapacity,
    int EnrollmentCount);  // ← computed at query time, not a navigation property