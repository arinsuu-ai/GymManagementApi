
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models;

// A scanner can submit its decoded member ID using this same request body.
public class AttendanceRequest
{
    [Required(ErrorMessage = "Member ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Member ID must be a positive number.")]
    public int? MemberId { get; set; }
}
