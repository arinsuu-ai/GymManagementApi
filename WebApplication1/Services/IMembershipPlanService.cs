// Services/IMembershipPlanService.cs
using GymManagementSystem.DTOs;

namespace GymManagementSystem.Services;

public interface IMembershipPlanService
{
    Task<List<MembershipPlanResponseDto>> GetAllAsync();
    Task<MembershipPlanResponseDto> GetByIdAsync(int id);
    Task<MembershipPlanResponseDto> CreateAsync(CreateMembershipPlanDto dto);
    Task<MembershipPlanResponseDto> UpdateAsync(int id, UpdateMembershipPlanDto dto);
    Task DeleteAsync(int id);
}