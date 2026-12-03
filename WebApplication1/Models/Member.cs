using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Models;

// TRD 6.2 Member
public class Member
{
    public int Id { get; set; }                       // Primary Key
    public string Name { get; set; } = string.Empty;  // Member's full name
    public string Email { get; set; } = string.Empty; // Unique, valid email (stored in lowercase)
    public string Phone { get; set; } = string.Empty; // Member's contact number
    public int MembershipPlanId { get; set; }         // Foreign Key to MembershipPlan
    public MembershipPlan? MembershipPlan { get; set; }

    // Set by the system (NOT by the request body) when a plan is assigned or changed.
    // Needed so the system can tell if a membership is active or expired (FR-29, FR-57).
    public DateTime MembershipStartDate { get; set; }

    // Computed values - not stored in the database. MembershipPlan must be loaded.
    [NotMapped]
    public DateTime? MembershipEndDate =>
        MembershipPlan is null ? null : MembershipStartDate.AddDays(MembershipPlan.DurationInDays);

    [NotMapped]
    public bool IsMembershipActive =>
        MembershipEndDate is { } end && end > DateTime.UtcNow;
}
