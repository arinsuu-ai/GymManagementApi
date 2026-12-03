
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models;

public class AttendanceCreateRequest
{
    [Required(ErrorMessage = "Member ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Member ID must be a positive number.")]
    public int? MemberId { get; set; }

    [Required(ErrorMessage = "Check-in time is required.")]
    public DateTime? CheckInTime { get; set; }
}
