// Repositories/IMembershipPlanRepository.cs
using GymManagementSystem.Models;

namespace GymManagementSystem.Repositories;

public interface IMembershipPlanRepository
{
    Task<List<MembershipPlan>> GetAllAsync();
    Task<MembershipPlan?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<bool> IsAssignedToMemberAsync(int id);
    Task<MembershipPlan> AddAsync(MembershipPlan plan);
    Task UpdateAsync(MembershipPlan plan);
    Task DeleteAsync(MembershipPlan plan);
}