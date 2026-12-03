// DTOs/MembershipPlanDtos.cs
namespace GymManagementSystem.DTOs;

public class CreateMembershipPlanDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? DurationInDays { get; set; }
}

public class UpdateMembershipPlanDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? DurationInDays { get; set; }
}

public class MembershipPlanResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationInDays { get; set; }
}