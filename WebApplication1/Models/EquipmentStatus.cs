namespace GymManagementSystem.Models;

public static class EquipmentStatus
{
    public const string Available = "Available";
    public const string UnderMaintenance = "Under Maintenance";
    public const string Retired = "Retired";

    private static readonly string[] All = { Available, UnderMaintenance, Retired };

    /// <summary>Case-insensitive check; returns the canonical spelling.</summary>
    public static bool TryNormalize(string? value, out string normalized)
    {
        normalized = All.FirstOrDefault(s =>
            string.Equals(s, value?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
        return normalized.Length > 0;
    }
}
