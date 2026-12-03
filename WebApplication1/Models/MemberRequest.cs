using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models;

// Request body for POST /api/members and PUT /api/members/{id}  (TRD 7.2, FR-25)
public class MemberRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2 to 100 characters.")]
    [RegularExpression(@"^\p{L}[\p{L}\s.'\-]*$",
        ErrorMessage = "Name may only contain letters, spaces, periods, apostrophes and hyphens.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [StringLength(150, ErrorMessage = "Email must not exceed 150 characters.")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^\+?[0-9]{7,15}$",
        ErrorMessage = "Invalid phone number. Use 7 to 15 digits, with an optional leading + (e.g. 09171234567).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Membership plan ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Membership plan ID must be a positive number.")]
    public int? MembershipPlanId { get; set; }
}
