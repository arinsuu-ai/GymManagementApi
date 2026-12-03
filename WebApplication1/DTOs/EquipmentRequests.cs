using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Api.DTOs;

/// <summary>Body for POST /api/equipment and PUT /api/equipment/{id}.</summary>
public class EquipmentRequest
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name must be 100 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
    public int Quantity { get; set; }

    /// <summary>Available / Under Maintenance / Retired. Defaults to Available when omitted.</summary>
    public string? Status { get; set; }

    public DateTime? NextMaintenanceDate { get; set; }
}

/// <summary>Body for PATCH /api/equipment/{id}/status.</summary>
public class UpdateEquipmentStatusRequest
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Status is required.")]
    public string? Status { get; set; }
}
