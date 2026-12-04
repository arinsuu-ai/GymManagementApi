using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models;

// Request body for POST /api/members and PUT /api/members/{id}  (TRD 6.2, 7.2, FR-25)
// Invalid input is rejected with 400 before it reaches the service.
public class MemberRequest
{
    // Full name: letters (any language), spaces, periods, apostrophes and hyphens.
    // Must start with a letter and be at least 2 characters (e.g. "Juan Dela Cruz", "Ma. Clara", "O'Neil").
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name must not exceed 100 characters.")]
    [RegularExpression(@"^\s*\p{L}[\p{L}\p{M} .'\-]*[\p{L}\p{M}.]\s*$",
        ErrorMessage = "Invalid name. Use at least 2 characters: letters, spaces, periods, apostrophes and hyphens only.")]
    public string Name { get; set; } = string.Empty;

    // Unique (checked in the service), valid email format (TC-M03).
    [Required(ErrorMessage = "Email is required.")]
    [StringLength(150, ErrorMessage = "Email must not exceed 150 characters.")]
    [RegularExpression(
        @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9](?:[A-Za-z0-9\-]*[A-Za-z0-9])?(?:\.[A-Za-z0-9](?:[A-Za-z0-9\-]*[A-Za-z0-9])?)*\.[A-Za-z]{2,}$",
        ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^\+?[0-9]{7,15}$",
        ErrorMessage = "Invalid phone number. Use 7 to 15 digits, with an optional leading + (e.g. 09171234567).")]
    public string Phone { get; set; } = string.Empty;

    // Must point to an existing plan (checked in the service -> 404, TC-M05).
    [Required(ErrorMessage = "Membership plan ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Membership plan ID must be a positive number.")]
    public int? MembershipPlanId { get; set; }
}
