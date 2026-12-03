// DTOs/TrainerDtos.cs
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs;

public class TrainerRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2 to 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Specialty is required.")]
    [StringLength(100, ErrorMessage = "Specialty must not exceed 100 characters.")]
    public string Specialty { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "Invalid phone number. It must be exactly 11 digits.")]
    public string Phone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class TrainerResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}