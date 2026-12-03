
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models;

public class AttendanceUpdateRequest
{
    public DateTime? CheckInTime { get; set; }

    [Required(ErrorMessage = "Check-out time is required.")]
    public DateTime? CheckOutTime { get; set; }
}
