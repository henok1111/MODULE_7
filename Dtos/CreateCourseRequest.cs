using System.ComponentModel.DataAnnotations;

namespace TmsApi.Dtos;

public record CreateCourseRequest
{
    [Required]
    [RegularExpression(@"^[A-Z]{3}-\d{3}$",
        ErrorMessage = "Code must follow the pattern XXX-000 (e.g., CSE-101).")]
    // ↑ Regex breakdown:
    // ^        = start of string
    // [A-Z]{3} = exactly 3 uppercase letters
    // -        = a literal hyphen
    // \d{3}    = exactly 3 digits
    // $        = end of string
    // Valid: "CSE-101", "MAT-202"
    // Invalid: "cse-101" (lowercase), "CS-101" (2 letters), "CSE101" (no hyphen)
    public required string Code { get; init; }

    [Required]
    [MaxLength(200)]
    public required string Title { get; init; }

    [Range(1, 200)]
    // ↑ MaxCapacity must be between 1 and 200
    // 0 makes no sense (empty course), 201+ is unrealistic for a classroom
    public int MaxCapacity { get; init; }
}