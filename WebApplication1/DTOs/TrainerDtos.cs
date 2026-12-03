// DTOs/TrainerDtos.cs
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs;

public class TrainerRequest
{
    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Specialty is required.")]
    public string Specialty { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Invalid phone number.")]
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