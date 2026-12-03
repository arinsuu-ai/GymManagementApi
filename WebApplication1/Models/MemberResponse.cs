namespace GymManagementSystem.Models;

public class MemberResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int MembershipPlanId { get; set; }
    public string? MembershipPlanName { get; set; }
    public DateTime MembershipStartDate { get; set; }
    public DateTime? MembershipEndDate { get; set; }
    public bool IsMembershipActive { get; set; }
}
