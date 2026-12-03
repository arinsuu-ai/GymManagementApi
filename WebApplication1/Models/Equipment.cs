// Models/Equipment.cs
namespace GymManagementSystem.Models;

public class Equipment
{
    public int Id { get; set; }                         // Primary key
    public string Name { get; set; } = string.Empty;    // Unique
    public int Quantity { get; set; }                   // Must be > 0
    public string Status { get; set; } = EquipmentStatus.Available;
    public DateTime? NextMaintenanceDate { get; set; }  // Optional
}